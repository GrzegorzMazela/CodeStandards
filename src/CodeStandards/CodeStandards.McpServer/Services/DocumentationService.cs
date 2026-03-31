using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;

internal sealed class DocumentationService
{
    private readonly IReadOnlyList<LoadedDocument> _documents;

    private static readonly char[] WordSeparators =
        [' ', '\t', '\n', '\r', '.', ',', ':', ';', '!', '?', '(', ')', '[', ']', '{', '}', '"', '\'', '/'];

    private static readonly HashSet<string> StopWords = new(StringComparer.OrdinalIgnoreCase)
    {
        "a", "an", "the", "and", "or", "but", "in", "on", "at", "to", "for", "of", "with",
        "by", "from", "is", "are", "was", "were", "be", "been", "being", "have", "has", "had",
        "do", "does", "did", "will", "would", "could", "should", "may", "might", "shall",
        "it", "its", "this", "that", "these", "those", "we", "you", "he", "she", "they",
        "i", "me", "my", "your", "our", "their", "how", "what", "when", "where", "which", "who"
    };

    public DocumentationService(ILogger<DocumentationService> logger)
    {
        _documents = LoadAllDocuments();
        logger.LogInformation(
            "Documentation service ready: {Total} documents loaded ({Backend} backend, {Frontend} frontend)",
            _documents.Count,
            _documents.Count(d => d.Metadata.Domain == "backend"),
            _documents.Count(d => d.Metadata.Domain == "frontend"));
    }

    public IReadOnlyList<LoadedDocument> GetAll(string domain = "both") =>
        _documents
            .Where(d => domain is "both" || d.Metadata.Domain == domain)
            .OrderBy(d => d.Metadata.FileName)
            .ToList();

    public LoadedDocument? GetByDocumentId(string id) =>
        _documents.FirstOrDefault(d => d.Metadata.DocumentId.Equals(id, StringComparison.OrdinalIgnoreCase));

    public LoadedDocument? GetByFileName(string fileName, string? domain = null) =>
        _documents.FirstOrDefault(d =>
            d.Metadata.FileName.Equals(fileName, StringComparison.OrdinalIgnoreCase) &&
            (domain is null || d.Metadata.Domain == domain));

    public IReadOnlyList<(DocumentSection Section, double Score)> Search(
        string query, string domain = "both", int maxResults = 5)
    {
        var tokens = Tokenize(query);
        if (tokens.Length == 0) return [];

        return _documents
            .Where(d => domain is "both" || d.Metadata.Domain == domain)
            .SelectMany(d => d.Sections)
            .Select(s => (Section: s, Score: ScoreSection(s, tokens)))
            .Where(x => x.Score > 0)
            .OrderByDescending(x => x.Score)
            .Take(maxResults)
            .ToList();
    }

    private static double ScoreSection(DocumentSection section, string[] tokens)
    {
        double score = 0;
        var headingLower = section.Heading.ToLower();
        var contentLower = section.Content.ToLower();
        var tagText = string.Join(" ", section.Source.Tags).ToLower();
        var useCaseText = string.Join(" ", section.Source.UseCases).ToLower();
        var titleLower = section.Source.Title.ToLower();

        foreach (var token in tokens)
        {
            if (headingLower.Contains(token)) score += 5.0;
            if (titleLower.Contains(token)) score += 3.0;
            score += CountOccurrences(tagText, token) * 3.0;
            score += CountOccurrences(useCaseText, token) * 2.5;
            score += CountOccurrences(contentLower, token) * 1.0;
        }

        // Penalise very long sections slightly so targeted sections rank higher
        if (contentLower.Length > 2000) score *= 0.85;

        return score;
    }

    private static int CountOccurrences(string text, string word)
    {
        if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(word)) return 0;
        int count = 0, idx = 0;
        while ((idx = text.IndexOf(word, idx, StringComparison.Ordinal)) >= 0)
        {
            count++;
            idx += word.Length;
        }
        return count;
    }

    private static string[] Tokenize(string query) =>
        query.ToLower()
             .Split(WordSeparators, StringSplitOptions.RemoveEmptyEntries)
             .Where(t => t.Length > 2 && !StopWords.Contains(t))
             .Distinct()
             .ToArray();

    // -------------------------------------------------------------------------
    // Document loading
    // -------------------------------------------------------------------------

    private static List<LoadedDocument> LoadAllDocuments()
    {
        var assembly = Assembly.GetExecutingAssembly();
        var docs = new List<LoadedDocument>();

        foreach (var resourceName in assembly.GetManifestResourceNames().OrderBy(n => n))
        {
            string domain;
            if (resourceName.Contains(".docs.backend.")) domain = "backend";
            else if (resourceName.Contains(".docs.frontend.")) domain = "frontend";
            else continue;

            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream is null) continue;

            using var reader = new StreamReader(stream, Encoding.UTF8);
            var content = reader.ReadToEnd();
            var fileName = ExtractFileName(resourceName, domain);
            var metadata = ParseFrontmatter(content, domain, fileName, resourceName);
            var sections = ParseSections(content, metadata);
            docs.Add(new LoadedDocument(metadata, content, sections));
        }

        return docs;
    }

    private static string ExtractFileName(string resourceName, string domain)
    {
        var marker = $".docs.{domain}.";
        var idx = resourceName.IndexOf(marker, StringComparison.Ordinal);
        return idx >= 0 ? resourceName[(idx + marker.Length)..] : resourceName;
    }

    // -------------------------------------------------------------------------
    // YAML front-matter parsing
    // -------------------------------------------------------------------------

    private static DocumentMetadata ParseFrontmatter(
        string content, string domain, string fileName, string resourceName)
    {
        var documentId = ExtractScalar(content, "document_id") ?? $"{domain.ToUpper()}-{fileName}";
        var title = ExtractScalar(content, "title") ?? fileName;
        var version = ExtractScalar(content, "version") ?? "1.0.0";
        var status = ExtractScalar(content, "status") ?? "normative";
        var tags = ExtractList(content, "tags");
        var useCases = ExtractList(content, "use_cases");
        return new DocumentMetadata(documentId, title, domain, resourceName, fileName, tags, useCases, status, version);
    }

    private static string? ExtractScalar(string content, string key)
    {
        var m = Regex.Match(content, $@"^{key}:\s*(.+)$", RegexOptions.Multiline);
        return m.Success ? m.Groups[1].Value.Trim() : null;
    }

    private static string[] ExtractList(string content, string key)
    {
        var lines = content.Split('\n');
        var results = new List<string>();
        bool inFrontmatter = false, inSection = false;
        int fenceCount = 0;

        foreach (var line in lines)
        {
            if (line.TrimEnd() == "---")
            {
                fenceCount++;
                if (fenceCount > 1) break;
                inFrontmatter = true;
                continue;
            }
            if (!inFrontmatter) continue;

            if (line.StartsWith($"{key}:")) { inSection = true; continue; }

            if (inSection)
            {
                var trimmed = line.TrimStart();
                if (trimmed.StartsWith("- "))
                    results.Add(trimmed[2..].Trim());
                else if (trimmed.Length > 0 && !trimmed.StartsWith(' ') && !trimmed.StartsWith('\t'))
                    inSection = false;
            }
        }
        return [.. results];
    }

    // -------------------------------------------------------------------------
    // Markdown section parsing
    // -------------------------------------------------------------------------

    private static List<DocumentSection> ParseSections(string content, DocumentMetadata metadata)
    {
        var sections = new List<DocumentSection>();

        // Skip YAML front-matter
        int bodyStart = 0;
        if (content.StartsWith("---"))
        {
            var end = content.IndexOf("\n---", 3, StringComparison.Ordinal);
            if (end >= 0) bodyStart = end + 4;
        }

        var body = content[bodyStart..].TrimStart();
        var lines = body.Split('\n');

        string currentHeading = metadata.Title;
        int currentLevel = 1;
        var currentContent = new StringBuilder();

        foreach (var line in lines)
        {
            var hm = Regex.Match(line, @"^(#{1,6})\s+(.+)$");
            if (hm.Success)
            {
                if (currentContent.Length > 30)
                    sections.Add(new DocumentSection(
                        currentHeading, currentLevel, currentContent.ToString().Trim(), metadata));

                currentHeading = hm.Groups[2].Value.Trim();
                currentLevel = hm.Groups[1].Value.Length;
                currentContent.Clear();
            }
            else
            {
                currentContent.AppendLine(line);
            }
        }

        if (currentContent.Length > 30)
            sections.Add(new DocumentSection(
                currentHeading, currentLevel, currentContent.ToString().Trim(), metadata));

        return sections;
    }
}
