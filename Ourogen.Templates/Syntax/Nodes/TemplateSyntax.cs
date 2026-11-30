using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal abstract class TemplateSyntax
    {
        protected TemplateSyntax(TextSpan textSpan)
        {
            this.TextSpan = textSpan;
        }

        public TextSpan TextSpan { get; }
    }
}