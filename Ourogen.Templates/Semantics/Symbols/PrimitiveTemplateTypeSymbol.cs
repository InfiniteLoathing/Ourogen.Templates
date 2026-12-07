using System;
using Ourogen.Templates.Exceptions;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics.Symbols
{
    internal class PrimitiveTemplateTypeSymbol : ITemplateTypeSymbol
    {
        public PrimitiveTemplateTypeSymbol(TemplateType type)
        {
            this.Type = type;
        }

        public TemplateType Type { get; }

        public bool TryGetProperty(string identifier, out TemplatePropertySymbol propertySymbol)
        {
            propertySymbol = null;
            return false;
        }

        public bool CanRegisterProperties => false;

        public void RegisterProperty(ValueSyntax syntax, out TemplatePropertySymbol propertySymbol)
        {
            //current: fatal error
            throw new InvalidTemplateException(string.Empty);
        }

        public string ToCSharpTypeName()
        {
            switch (this.Type)
            {
                case TemplateType.String:
                    return "string";
                case TemplateType.Bool:
                    return "bool";
                case TemplateType.Object:
                    throw new InvalidTemplateException("Cannot find CSharp type name for non primitive type");
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}