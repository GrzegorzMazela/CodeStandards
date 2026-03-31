internal record LoadedDocument(
    DocumentMetadata Metadata,
    string FullContent,
    IReadOnlyList<DocumentSection> Sections
);
