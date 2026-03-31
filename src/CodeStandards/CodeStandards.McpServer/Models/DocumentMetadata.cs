internal record DocumentMetadata(
    string DocumentId,
    string Title,
    string Domain,
    string ResourceName,
    string FileName,
    string[] Tags,
    string[] UseCases,
    string Status,
    string Version
);
