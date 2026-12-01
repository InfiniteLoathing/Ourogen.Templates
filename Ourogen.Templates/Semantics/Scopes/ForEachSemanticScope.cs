using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics
{
    internal class ForEachSemanticScope : ISemanticScope
    {
        private readonly ValueSemantic _iteratorSemantic;

        private readonly string _iteratorIdentifier;
        
        public ForEachSemanticScope(ValueSemantic iteratorSemantic, string iteratorIdentifier)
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

        public bool TryRegister(ValuePartSyntax syntax, out ValueSemantic semantic)
        {
            semantic = null;
            return false;
        }
    }
}