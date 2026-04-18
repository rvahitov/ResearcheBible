namespace ResearchBible.Library.Exceptions;

public sealed class ConnectionStringNotProvidedException(string connectionStringName)
    : LibraryException($"Connection string '{connectionStringName}' was not provided.");