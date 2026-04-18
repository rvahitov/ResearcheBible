using System;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using ResearchBible.Library.Domain;

namespace ResearchBible.Library.EntityFramework.Converters;

internal sealed class TextUnitIdConverter() :
    ValueConverter<TextUnitId, Guid>(id => id.Value, guid => new TextUnitId(guid));