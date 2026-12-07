using System.Collections.Immutable;
using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class ReplaceDirectiveSyntax : DirectiveSyntax
    {
        public override DirectiveKind DirectiveKind => DirectiveKind.Replace;

        public ReplaceDirectiveSyntax(ImmutableArray<ReplacementArgumentSyntax> arguments, TextSpan textSpan)
            : base(textSpan)
        {
            this.Arguments = arguments;
        }

        public ImmutableArray<ReplacementArgumentSyntax> Arguments { get; }
    }
}