using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics.Symbols
{
    internal static class ValueSymbolFactory
    {
        public static ExtensibleValueTypeSymbol CreateExtensible(TemplateValueType type, string name)
        {
            return new ExtensibleValueTypeSymbol(type, name);
        }
        
        public static ValuePropertySymbol CreateProperty(ValuePartSyntax valuePartSyntax)
        {
            return CreateProperty(valuePartSyntax.Type, valuePartSyntax.Identifier, valuePartSyntax.IsArray);
        }

        private static ValuePropertySymbol CreateProperty(TemplateValueType type, string identifier, bool isArray)
        {
            return type == TemplateValueType.Object
                ? new ValuePropertySymbol(new ExtensibleValueTypeSymbol(type, identifier), identifier, isArray)
                : new ValuePropertySymbol(new ValueTypeSymbol(type), identifier, isArray);
        }
    }
}