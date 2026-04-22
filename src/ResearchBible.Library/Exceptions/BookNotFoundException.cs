using ResearchBible.Library.Domain;

namespace ResearchBible.Library.Exceptions;

public sealed class BookNotFoundException(BookId bookId)
    : EntityNotFoundException(nameof(Book), bookId);