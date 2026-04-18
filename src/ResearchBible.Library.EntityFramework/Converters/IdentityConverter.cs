using System;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ResearchBible.Library.Domain;

namespace ResearchBible.Library.EntityFramework.Converters;

internal sealed class BookIdConverter() : ValueConverter<BookId, Guid>(id => id.Value, guid => new BookId(guid));