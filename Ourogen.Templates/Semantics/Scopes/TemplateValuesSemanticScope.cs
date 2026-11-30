using System.Linq;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics
{
    internal class TemplateValuesSemanticScope : ISemanticScope
    {
        private readonly ValueSemantic _templateValues;
        
        public TemplateValuesSemanticScope(ValueSemantic templateValues)
        {
            _templateValues = templateValues;
        }

        public bool TryGet(string identifier, out ValueSemantic semantic) =>
            _templateValues.TryGetProperty(identifier, out semantic);

        public bool TryRegister(ValuePartSyntax syntax, out ValueSemantic semantic) =>
            _templateValues.TryRegisterProperty(syntax, out semantic);
    }
}