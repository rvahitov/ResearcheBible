using System;
using SequentialGuid;

namespace ResearchBible.Library.Domain;

public sealed record BookId(Guid Value) : Identity(Value)
{
    public static readonly BookId Empty = new(Guid.Empty);
    public static class Factory
    {
        private static readonly Guid Namespace = Guid.Parse("D1C1CCAE-E563-4B5B-B52B-02D841719479");
        public static BookId NewDeterministic(string name) => new(GuidV8Name.Create(Namespace, name));
    }
}