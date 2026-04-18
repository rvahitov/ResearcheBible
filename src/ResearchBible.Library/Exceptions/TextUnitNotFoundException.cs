using ResearchBible.Library.Domain;

namespace ResearchBible.Library.Exceptions;

public sealed class TextUnitNotFoundException(TextUnitId textUnitId)
    : LibraryException($"Text unit with id {textUnitId} not found");