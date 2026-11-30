using System;
using System.Collections.Generic;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics
{
    internal class ExtensibleValueTypeSymbol : ValueTypeSymbol
    {

        public ExtensibleValueTypeSymbol(TemplateValueType type, string name) : base(type)
        {
            this.Name = name;
            this.Properties = this.Type == TemplateValueType.Object
                ? new Dictionary<string, ValuePropertySymbol>()
                : null;
        }

        public string Name { get; }

        public Dictionary<string, ValuePropertySymbol> Properties { get; }

        public override bool TryGetProperty(string identifier, out ValuePropertySymbol propertySymbol)
        {
            return this.Properties.TryGetValue(identifier, out propertySymbol);
        }

        public override bool TryRegisterProperty(ValuePartSyntax syntax, out ValuePropertySymbol propertySymbol)
        {
            propertySymbol = ValueSymbolFactory.CreateProperty(syntax);
            this.Properties.Add(syntax.Identifier, propertySymbol);
            return true;
        }

        public override string ToCSharpTypeName()
        {
            return $"{this.Name}Base";
        }
    }
}