using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Semantics
{
    internal interface ISemanticScope
    {
        bool TryGet(string identifier, out ValueSemantic semantic);
        
        bool TryRegister(ValuePartSyntax syntax, out ValueSemantic semantic);
    }
}