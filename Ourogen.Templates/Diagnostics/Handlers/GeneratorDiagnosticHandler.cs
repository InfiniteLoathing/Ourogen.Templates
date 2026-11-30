using System.Collections.Generic;
using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Diagnostics.Handlers
{
    internal class GeneratorDiagnosticHandler : IDiagnosticHandler
    {
        public bool SkipTextProcessing { get; private set; }
        
        public void Handle(ITemplateDiagnostic diagnostic, TextSpan textSpan)
        {
            this.SkipTextProcessing = true;
        }

        public void Handle(ITemplateDiagnostic diagnostic, TextSpan textSpan, IEnumerable<TextSpan> additionalTextSpans)
        {
            this.SkipTextProcessing = true;
        }
    }
}