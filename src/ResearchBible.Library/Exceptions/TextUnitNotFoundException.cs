using ResearchBible.Library.Domain;

namespace ResearchBible.Library.Exceptions;

public sealed class TextUnitNotFoundException(TextUnitId textUnitId)
    : EntityNotFoundException(nameof(TextUnit), textUnitId);