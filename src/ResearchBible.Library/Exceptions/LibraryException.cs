using System;

namespace ResearchBible.Library.Exceptions;

public abstract class LibraryException(string message, Exception? innerException = null) :
    Exception(message, innerException);