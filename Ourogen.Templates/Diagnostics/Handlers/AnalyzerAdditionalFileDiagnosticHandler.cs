using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Diagnostics.Handlers
{
    internal class AnalyzerAdditionalFileDiagnosticHandler : IDiagnosticHandler
    {
        private readonly string _filePath;
        private readonly SourceText _sourceText;
        private readonly Action<Diagnostic> _reportDiagnostic;

        public AnalyzerAdditionalFileDiagnosticHandler(
            string filePath,
            SourceText sourceText,
            Action<Diagnostic> reportDiagnostic)
        {
            _filePath = filePath;
            _sourceText = sourceText;
            _reportDiagnostic = reportDiagnostic;
        }

        public bool SkipTextProcessing => false;

        public void Handle(ITemplateDiagnostic diagnostic, TextSpan textSpan)
        {
            _reportDiagnostic(diagnostic.CreateDiagnostic(this.GetLocation(textSpan)));
        }

        public void Handle(ITemplateDiagnostic diagnostic, TextSpan textSpan, IEnumerable<TextSpan> additionalTextSpans)
        {
            _reportDiagnostic(
                diagnostic.CreateDiagnostic(
                    this.GetLocation(textSpan),
                    additionalTextSpans.Select(this.GetLocation)));
        }

        private Location GetLocation(TextSpan textSpan) =>
            Location.Create(_filePath, textSpan, _sourceText.Lines.GetLinePositionSpan(textSpan));
    }
}