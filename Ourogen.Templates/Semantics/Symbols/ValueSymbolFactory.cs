using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics.Symbols
{
    internal static class ValueSymbolFactory
    {
        public static ExtensibleObjectTemplateTypeSymbol CreateExtensibleObject(TemplateType type, string name)
        {
            return new ExtensibleObjectTemplateTypeSymbol(name);
        }
        
        public static TemplatePropertySymbol CreateProperty(ValueSyntax valueSyntax)
        {
            return CreateProperty(valueSyntax.Type, valueSyntax.Identifier, valueSyntax.IsArray);
        }

        private static TemplatePropertySymbol CreateProperty(TemplateType type, string identifier, bool isArray)
        {
            return type == TemplateType.Object
                ? new TemplatePropertySymbol(new ExtensibleObjectTemplateTypeSymbol(identifier), identifier, isArray)
                : new TemplatePropertySymbol(new PrimitiveTemplateTypeSymbol(type), identifier, isArray);
        }
    }
}