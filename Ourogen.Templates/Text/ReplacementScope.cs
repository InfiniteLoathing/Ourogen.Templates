using System.Collections.Generic;
using System.Collections.Immutable;

namespace Ourogen.Templates.Text
{
    internal class ReplacementScope
    {
        private readonly Stack<ImmutableArray<Replacement>> _replacements = new Stack<ImmutableArray<Replacement>>();

        public void Enter(ImmutableArray<Replacement> newReplacements)
        {
            _replacements.Push(newReplacements);
        }

        public void Exit()
        {
            _replacements.Pop();
        }
        
        
    }
}