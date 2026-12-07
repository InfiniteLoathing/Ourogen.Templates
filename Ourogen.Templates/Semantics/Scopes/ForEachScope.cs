using Ourogen.Templates.Exceptions;
using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics.Scopes
{
    internal class ForEachScope : ISemanticScope
    {
        private readonly ValueSemantic _iteratorSemantic;

        private readonly string _iteratorIdentifier;
        
        public ForEachScope(ValueSemantic iteratorSemantic, string iteratorIdentifier)
        {
            _iteratorSemantic = iteratorSemantic;
            _iteratorIdentifier = iteratorIdentifier;
        }

        public bool TryGet(string identifier, out ValueSemantic semantic)
        {
            if (_iteratorIdentifier != identifier)
            {
                semantic = null;
                return false;
            }

            semantic = _iteratorSemantic;
            return true;
        }

        public bool CanRegisterProperties => false;

        public void Register(ValueSyntax syntax, out ValueSemantic semantic)
        {
            // current: fatal error
            throw new InvalidTemplateException(string.Empty);
        }
    }
}