using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Syntax.Nodes
{
    internal class ValueSyntax : TemplateSyntax, IHasTemplateValueType
    {
        public ValueSyntax(TemplateType type, string identifier, bool isArray, TextSpan textSpan) : base(textSpan)
        {
            this.Type = type;
            this.Identifier = identifier;
            this.IsArray = isArray;
        }

        public TemplateType Type { get; }
        
        public string Identifier { get; }
        
        public bool IsArray { get; }
    }
}