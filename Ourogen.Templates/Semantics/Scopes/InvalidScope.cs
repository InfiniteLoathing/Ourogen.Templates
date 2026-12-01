using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics.Scopes
{
    internal class InvalidScope : ISemanticScope
    {
        public static InvalidScope Instance { get; } = new InvalidScope();

        private InvalidScope()
        {
            
        }
        
        public bool TryGet(string identifier, out ValueSemantic semantic)
        {
            semantic = null;
            return false;
        }

        public bool TryRegister(ValuePartSyntax syntax, out ValueSemantic semantic)
        {
            semantic = null;
            return false;
        }
    }
}