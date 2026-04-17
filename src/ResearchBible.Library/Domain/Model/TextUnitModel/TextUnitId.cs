using System;
using SequentialGuid;

namespace ResearchBible.Library.Domain;

public sealed record TextUnitId(Guid Value) : Identity(Value)
{
    public static readonly TextUnitId Empty = new(Guid.Empty);
    public static class Factory
    {
        public static TextUnitId NewDeterministic(BookId bookId, uint chapterNumber, uint textUnitNumber)
        {
            var bytes = new byte[8];
            Array.Copy(BitConverter.GetBytes(chapterNumber), 0, bytes, 0, 4);
            Array.Copy(BitConverter.GetBytes(textUnitNumber), 0, bytes, 4, 4);
            var guid = GuidV8Name.Create(bookId.Value, bytes);
            return new TextUnitId(guid);
        }
    }
}