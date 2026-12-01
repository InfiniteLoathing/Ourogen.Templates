using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class ValuePartSyntax : TemplateSyntax, ITemplateValue
    {
        public ValuePartSyntax(TemplateValueType type, string identifier, bool isArray, TextSpan textSpan) : base(textSpan)
        {
            this.Type = type;
            this.Identifier = identifier;
            this.IsArray = isArray;
        }

        public TemplateValueType Type { get; }
        
        public string Identifier { get; }
        
        public bool IsArray { get; }
    }
}