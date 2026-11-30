using System.Collections.Generic;
using Microsoft.CodeAnalysis;
using Ourogen.Templates.Extensions;

namespace Ourogen.Templates.Diagnostics
{
    internal class InvalidArgumentDiagnostic : ITemplateDiagnostic
    {
        private readonly string _directiveName;

        private readonly ITemplateValue _templateValue;
        
        public InvalidArgumentDiagnostic(string directiveName, ITemplateValue templateValue)
        {
            _directiveName = directiveName;
            _templateValue = templateValue;
        }

        public Diagnostic CreateDiagnostic(Location location, IEnumerable<Location> additionalLocations = null) =>
            Diagnostic.Create(
                descriptor: DiagnosticDescriptors.InvalidArgument,
                location: location,
                additionalLocations: additionalLocations,
                _directiveName,
                _templateValue.ToDiagnosticTypeName());
    }
}