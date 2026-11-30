using System.Collections.Immutable;
using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class ReplaceDirectiveSyntax : DirectiveSyntax
    {
        public override DirectiveKind DirectiveKind => DirectiveKind.Replace;

        public ReplaceDirectiveSyntax(ImmutableArray<ValueSyntax> values, TextSpan textSpan) : base(textSpan)
        {
            this.Values = values;
        }

        public ImmutableArray<ValueSyntax> Values { get; }
    }
}