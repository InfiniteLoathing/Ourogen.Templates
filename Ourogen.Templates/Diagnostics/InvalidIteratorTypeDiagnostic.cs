using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Ourogen.Templates.Extensions;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Diagnostics
{
    internal class InvalidIteratorTypeDiagnostic : ITemplateDiagnostic
    {
        private readonly ValueSyntax _iteratorDefinition;
        private readonly ValueSyntax _arrayDefinition;

        public InvalidIteratorTypeDiagnostic(ValueSyntax iteratorDefinition, ValueSyntax arrayDefinition)
        {
            _iteratorDefinition = iteratorDefinition;
            _arrayDefinition = arrayDefinition;
        }

        public Diagnostic CreateDiagnostic(Location location, IEnumerable<Location> additionalLocations = null) =>
            Diagnostic.Create(
                descriptor: Descriptors.InvalidIteratorType,
                location: location,
                additionalLocations: additionalLocations,
                _iteratorDefinition.ToDiagnosticTypeName(),
                _arrayDefinition.ToDiagnosticTypeName());
    }
}