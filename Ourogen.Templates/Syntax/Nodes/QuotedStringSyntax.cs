using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class QuotedStringSyntax : TemplateSyntax
    {
        public QuotedStringSyntax(string value, TextSpan textSpan) : base(textSpan)
        {
            this.Value = value;
        }
        
        public string Value { get; }
    }
}