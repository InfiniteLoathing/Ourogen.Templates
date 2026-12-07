using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace Ourogen.Templates.Diagnostics
{
    internal class ValueReplacementDiagnostic : ITemplateDiagnostic
    {
        private readonly string _valueName;

        public ValueReplacementDiagnostic(string valueName)
        {
            _valueName = valueName;
        }
        
        public Diagnostic CreateDiagnostic(Location location, IEnumerable<Location> additionalLocations = null) =>
            Diagnostic.Create(
                descriptor: Descriptors.ValueReplacement,
                location: location,
                additionalLocations: additionalLocations,
                messageArgs: _valueName);
    }
}