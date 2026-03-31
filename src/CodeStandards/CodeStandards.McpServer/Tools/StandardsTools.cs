using ModelContextProtocol.Server;
using System.ComponentModel;
using System.Text;

[McpServerToolType]
internal sealed class StandardsTools(DocumentationService documentation)
{
    private const int MaxSectionPreviewLength = 1400;

    // -------------------------------------------------------------------------
    // search_standards — primary tool
    // -------------------------------------------------------------------------

    [McpServerTool, Description("""
        Searches engineering standards documentation and returns the most relevant sections ranked by relevance score.
        This is the PRIMARY tool — always call this first when you need coding guidance, patterns, or rules.
        Works across both frontend (React/TypeScript) and backend (.NET/ASP.NET Core) standards.

        Examples of effective queries:
          - 'JWT bearer authentication middleware'
          - 'CQRS command handler pattern'
          - 'TanStack Query cache invalidation'
          - 'form validation with Zod'
          - 'OpenTelemetry tracing setup'
          - 'Kafka event publishing'
          - 'API error ProblemDetails'
          - 'shadcn ui component theming'

        Returns scored sections with document references. Follow up with get_standard_document to read the full spec.
        """)]
    public string SearchStandards(
        [Description("Natural language query describing the topic, pattern, or problem. Be specific — include technology names, method names, or concept keywords.")]
        string query,
        [Description("Domain to search: 'frontend' (React/TypeScript/Vite), 'backend' (.NET/ASP.NET Core/EF Core), or 'both' for cross-stack topics.")]
        string domain = "both",
        [Description("Number of sections to return (1–10). Default is 5.")]
        int maxResults = 5)
    {
        if (string.IsNullOrWhiteSpace(query))
            return "Provide a search query describing the topic you need guidance on.";

        maxResults = Math.Clamp(maxResults, 1, 10);
        var results = documentation.Search(query, domain.ToLower(), maxResults);

        if (results.Count == 0)
            return $"""
                No relevant sections found for "{query}" in domain '{domain}'.
                Try:
                  - broadening the query (e.g. 'authentication' instead of 'PKCE flow')
                  - using domain='both' to search across frontend and backend
                  - calling list_standards to browse all available documents
                """;

        var sb = new StringBuilder();
        sb.AppendLine($"# Standards Search: \"{query}\"");
        sb.AppendLine($"*Domain: {domain} — {results.Count} result(s) ranked by relevance*");
        sb.AppendLine();

        for (int i = 0; i < results.Count; i++)
        {
            var (section, score) = results[i];
            var m = section.Source;
            var preview = section.Content.Length > MaxSectionPreviewLength
                ? section.Content[..MaxSectionPreviewLength] + "\n\n*[content truncated — use get_standard_document for the full document]*"
                : section.Content;

            sb.AppendLine("---");
            sb.AppendLine($"## [{i + 1}] {section.Heading}");
            sb.AppendLine($"**Document:** `{m.DocumentId}` — {m.Title} `({m.Domain})`");
            if (m.Tags.Length > 0)
                sb.AppendLine($"**Tags:** {string.Join(", ", m.Tags)}");
            sb.AppendLine($"**Relevance:** {score:F1}  ");
            sb.AppendLine();
            sb.AppendLine(preview);
            sb.AppendLine();
        }

        sb.AppendLine("---");
        sb.AppendLine("> Use `get_standard_document` with any Document ID above to read the complete specification.");
        return sb.ToString();
    }

    // -------------------------------------------------------------------------
    // get_standard_document
    // -------------------------------------------------------------------------

    [McpServerTool, Description("""
        Returns the full content of a specific engineering standard document.
        Use document IDs returned by search_standards or list_standards (e.g. 'FE-STD-005', 'MS-MCP-STD-004').
        Also accepts filenames (e.g. '05-state-management-and-data-fetching.md', '04-security-and-access.md').
        Use this when you need the complete, normative specification for a topic.
        """)]
    public string GetStandardDocument(
        [Description("Document ID (e.g. 'FE-STD-007', 'MS-MCP-STD-003') or filename (e.g. '03-api-and-contracts.md'). Use list_standards to discover all available IDs.")]
        string documentId)
    {
        var doc = documentation.GetByDocumentId(documentId)
                  ?? documentation.GetByFileName(documentId);

        if (doc is null)
            return $"""
                Document '{documentId}' not found.
                Use list_standards to see all available document IDs, or search_standards to find relevant content by topic.
                """;

        return doc.FullContent;
    }

    // -------------------------------------------------------------------------
    // list_standards
    // -------------------------------------------------------------------------

    [McpServerTool, Description("""
        Lists all available engineering standard documents with their IDs, titles, status, and use cases.
        Use this to discover what standards exist before fetching specific documents.
        Supports filtering by domain: 'frontend', 'backend', or 'both'.
        """)]
    public string ListStandards(
        [Description("Domain filter: 'frontend' for React/TypeScript standards, 'backend' for .NET/ASP.NET Core standards, 'both' to list everything.")]
        string domain = "both")
    {
        var docs = documentation.GetAll(domain.ToLower());
        if (docs.Count == 0)
            return $"No documents found for domain '{domain}'. Valid values: 'frontend', 'backend', 'both'.";

        var sb = new StringBuilder();
        sb.AppendLine($"# Engineering Standards Catalog — {domain}");
        sb.AppendLine();

        foreach (var group in docs.GroupBy(d => d.Metadata.Domain).OrderBy(g => g.Key))
        {
            sb.AppendLine($"## {group.Key.ToUpperInvariant()} Standards");
            sb.AppendLine();
            sb.AppendLine("| Document ID | Title | Status | Key Use Cases |");
            sb.AppendLine("|-------------|-------|--------|---------------|");

            foreach (var doc in group)
            {
                var useCases = doc.Metadata.UseCases.Length > 0
                    ? string.Join("; ", doc.Metadata.UseCases.Take(2))
                    : "—";
                sb.AppendLine($"| `{doc.Metadata.DocumentId}` | {doc.Metadata.Title} | {doc.Metadata.Status} | {useCases} |");
            }

            sb.AppendLine();
        }

        sb.AppendLine("> Use `search_standards` to find relevant sections or `get_standard_document` to read a full document.");
        return sb.ToString();
    }

    // -------------------------------------------------------------------------
    // get_quick_reference
    // -------------------------------------------------------------------------

    [McpServerTool, Description("""
        Returns a task-to-document routing table for quickly finding the right standard by development task.
        Use this when you know the category of work (e.g. 'authentication', 'forms', 'messaging') but not which document to read.
        Returns a table mapping tasks directly to document links.
        """)]
    public string GetQuickReference(
        [Description("Domain: 'frontend' for React/TypeScript tasks, 'backend' for .NET/ASP.NET Core tasks.")]
        string domain)
    {
        domain = domain.ToLower().Trim();
        if (domain is not ("frontend" or "backend"))
            return "Specify 'frontend' or 'backend' as the domain.";

        var doc = documentation.GetAll(domain)
            .FirstOrDefault(d => d.Metadata.FileName.Contains("quick-reference"));

        if (doc is null)
            return $"Quick reference for '{domain}' not found. Use list_standards to browse all documents.";

        return doc.FullContent;
    }
}
