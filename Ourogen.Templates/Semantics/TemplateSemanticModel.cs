using System.Collections.Generic;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics
{
    internal class TemplateSemanticModel
    {
        private Dictionary<ValueSyntax, ValueSemantic> ValueSemantics = new Dictionary<ValueSyntax, ValueSemantic>();
    }
}