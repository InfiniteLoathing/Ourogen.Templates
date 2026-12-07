using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics.Scopes
{
    internal class TemplateValuesScope : ISemanticScope
    {
        private readonly ValueSemantic _templateValues;
        
        public TemplateValuesScope(ValueSemantic templateValues)
        {
            _templateValues = templateValues;
        }

        public bool TryGet(string identifier, out ValueSemantic semantic) =>
            _templateValues.TryGetProperty(identifier, out semantic);

        public bool CanRegisterProperties => true;

        public void Register(ValueSyntax syntax, out ValueSemantic semantic) =>
            _templateValues.RegisterProperty(syntax, out semantic);
    }
}