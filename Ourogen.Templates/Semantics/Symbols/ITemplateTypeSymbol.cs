using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics.Symbols
{
    internal interface ITemplateTypeSymbol
    {
        TemplateType Type { get; }

        bool TryGetProperty(string identifier, out TemplatePropertySymbol propertySymbol);
        
        bool CanRegisterProperties { get; }

        void RegisterProperty(ValueSyntax syntax, out TemplatePropertySymbol propertySymbol);

        string ToCSharpTypeName();
    }
}