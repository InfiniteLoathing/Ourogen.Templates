using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Ourogen.Templates.Extensions;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Diagnostics
{
    internal class InvalidArgumentDiagnostic : ITemplateDiagnostic
    {
        private readonly ValueSyntax _argument;
        
        private readonly string _expectedType;
        
        public InvalidArgumentDiagnostic(ValueSyntax argument, string expectedType)
        {
            _argument = argument;
            _expectedType = expectedType;
        }

        public Diagnostic CreateDiagnostic(Location location, IEnumerable<Location> additionalLocations = null) =>
            Diagnostic.Create(
                descriptor: Descriptors.InvalidArgument,
                location: location,
                additionalLocations: additionalLocations,
                _argument.ToDiagnosticTypeName(),
                _expectedType);
    }
}