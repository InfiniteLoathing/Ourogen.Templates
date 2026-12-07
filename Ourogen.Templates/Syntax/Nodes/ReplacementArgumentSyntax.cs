using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class ReplacementArgumentSyntax : TemplateSyntax
    {
        public ValueAccessSyntax Replacement { get; }

        public ReplacementTextSyntax ReplacementText { get; }

        public ReplacementArgumentSyntax(
            ValueAccessSyntax replacement,
            ReplacementTextSyntax replacementText,
            TextSpan textSpan) : base(textSpan)
        {
            this.Replacement = replacement;
            this.ReplacementText = replacementText;
        }
    }
}