using System;
using Ourogen.Templates.Semantics.Symbols;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics
{
    internal class ValueSemantic : ITemplateValue
    {
        public ValueSemantic(string access, ValueTypeSymbol typeSymbol, bool isArray)
        {
            this.Access = access;
            this.TypeSymbol = typeSymbol;
            this.IsArray = isArray;
        }

        public string Access { get; }
        
        public ValueTypeSymbol TypeSymbol { get; }

        public TemplateValueType Type => this.TypeSymbol.Type;
        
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

        public bool TryRegisterProperty(ValuePartSyntax syntax, out ValueSemantic semantic)
        {
            if (!this.TypeSymbol.TryRegisterProperty(syntax, out var propertySymbol))
            {
                semantic = null;
                return false;
            }

            semantic = new ValueSemantic(
                access: $"{this.Access}.{syntax.Identifier}",
                typeSymbol: propertySymbol.TypeSymbol,
                isArray: propertySymbol.IsArray);
            return true;
        }
    }
}