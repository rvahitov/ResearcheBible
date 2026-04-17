namespace ResearchBible.Library.Exceptions;

public sealed class VersionNotChangedException()
    : LibraryException("Version not changed. No changes were applied to the entity.");