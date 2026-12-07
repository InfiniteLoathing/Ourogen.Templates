using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Ourogen.Templates.Extensions;
using Ourogen.Templates.Semantics;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Diagnostics
{
    internal class InvalidPropertyAccessDiagnostic : ITemplateDiagnostic
    {
        private readonly ValueSyntax _property;
        private readonly ValueSemantic _parent;

        public InvalidPropertyAccessDiagnostic(ValueSyntax property, ValueSemantic parent)
        {
            _property = property;
            _parent = parent;
        }
        
        public Diagnostic CreateDiagnostic(Location location, IEnumerable<Location> additionalLocations = null)
        {
            return Diagnostic.Create(
                descriptor: Descriptors.InvalidPropertyAccess,
                location: location,
                additionalLocations: additionalLocations,
                _property.Identifier,
                _parent.ToDiagnosticTypeName(),
                _parent.Access
            );
        }
    }
}