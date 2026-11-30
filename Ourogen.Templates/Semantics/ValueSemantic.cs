using System;
using Ourogen.Templates.Semantics.Symbols;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics
{
    internal class ValueSemantic : ITemplateValue
    {

        public ValueSemantic(string variableName, ValueTypeSymbol typeSymbol, bool isArray)
        {
            this.VariableName = variableName;
            this.TypeSymbol = typeSymbol;
            this.IsArray = isArray;
        }

        public string VariableName { get; }
        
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
                variableName: $"{this.VariableName}.{identifier}",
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
                variableName: $"{this.VariableName}.{syntax.Identifier}",
                typeSymbol: propertySymbol.TypeSymbol,
                isArray: propertySymbol.IsArray);
            return true;
        }
    }
}