using System;
using System.Collections.Generic;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Ourogen.Templates.Exceptions;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics
{
    // current: move from base class to interface and rename this to primitive
    internal class ValueTypeSymbol
    {
        public ValueTypeSymbol(TemplateValueType type)
        {
            this.Type = type;
        }

        public TemplateValueType Type { get; }

        public virtual bool TryGetProperty(string identifier, out ValuePropertySymbol propertySymbol)
        {
            propertySymbol = null;
            return false;
        }

        public virtual bool TryRegisterProperty(ValuePartSyntax syntax, out ValuePropertySymbol propertySymbol)
        {
            propertySymbol = null;
            return false;
        }

        public virtual string ToCSharpTypeName()
        {
            switch (this.Type)
            {
                case TemplateValueType.String:
                    return "string";
                case TemplateValueType.Bool:
                    return "bool";
                case TemplateValueType.Object:
                    throw new InvalidTemplateException("Cannot find CSharp type name for non primitive type");
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}