using Ourogen.Templates.Semantics.Symbols;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics
{
    internal class ValueSemantic : IHasTemplateValueType
    {
        public ValueSemantic(string access, ITemplateTypeSymbol typeSymbol, bool isArray)
        {
            this.Access = access;
            this.TypeSymbol = typeSymbol;
            this.IsArray = isArray;
        }

        public string Access { get; }
        
        public ITemplateTypeSymbol TypeSymbol { get; }

        public TemplateType Type => this.TypeSymbol.Type;
        
        public bool IsArray { get; }

        public bool TryGetProperty(string identifier, out ValueSemantic semantic)
        {
            if (!this.TypeSymbol.TryGetProperty(identifier, out var propertySymbol))
            {
                semantic = null;
                return false;
            }

            semantic = new ValueSemantic(
                access: $"{this.Access}.{identifier}",
                typeSymbol: propertySymbol.TypeSymbol,
                isArray: propertySymbol.IsArray);

            return true;
        }

        public bool CanRegisterProperties => this.TypeSymbol.CanRegisterProperties;

        public void RegisterProperty(ValueSyntax syntax, out ValueSemantic semantic)
        {
            this.TypeSymbol.RegisterProperty(syntax, out var propertySymbol);

            semantic = new ValueSemantic(
                access: $"{this.Access}.{syntax.Identifier}",
                typeSymbol: propertySymbol.TypeSymbol,
                isArray: propertySymbol.IsArray);
        }
    }
}