using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics.Scopes
{
    internal interface ISemanticScope
    {
        bool TryGet(string identifier, out ValueSemantic semantic);
        
        bool CanRegisterProperties { get; }
        
        void Register(ValueSyntax syntax, out ValueSemantic semantic);
    }
}