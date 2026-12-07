using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Ourogen.Templates.Extensions;
using Ourogen.Templates.Semantics;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Diagnostics
{
    internal class ValueTypeCollisionDiagnostic : ITemplateDiagnostic
    {
        private readonly ValueSyntax _collidingValue;
        private readonly ValueSemantic _existingSemantic;

        public ValueTypeCollisionDiagnostic(
            ValueSyntax syntax,
            ValueSemantic existingSemantic)
        {
            _collidingValue = syntax;
            _existingSemantic = existingSemantic;
        }
        
        public Diagnostic CreateDiagnostic(Location location, IEnumerable<Location> additionalLocations = null)
        {
            return Diagnostic.Create(
                descriptor: Descriptors.ValueTypeConflict,
                location: location,
                additionalLocations: additionalLocations,
                messageArgs: new object[]
                {
                    _collidingValue.Identifier,
                    _collidingValue.ToDiagnosticTypeName(),
                    _existingSemantic.ToDiagnosticTypeName()
                });
        }
    }
}