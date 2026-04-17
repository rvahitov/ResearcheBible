using System;

namespace ResearchBible.Library.Exceptions;

public abstract class LibraryException(string message, Exception? innerException = null) :
    Exception(message, innerException);

public sealed class IllegalStateException(string message) : LibraryException(message);