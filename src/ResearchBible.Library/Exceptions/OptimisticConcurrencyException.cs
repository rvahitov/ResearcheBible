using System;

namespace ResearchBible.Library.Exceptions;

public sealed class OptimisticConcurrencyException(string message, Exception? innerException = null) :
    LibraryException(message, innerException);