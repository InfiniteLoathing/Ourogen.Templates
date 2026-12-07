using Ourogen.Templates.Syntax.Nodes;

namespace Ourogen.Templates.Replacements
{
    internal class Replacement
    {
        // low: This creation logic feels like it should be elsewhere
        public Replacement(ReplacementArgumentSyntax replacementArgument, string access)
        {
            this.String = replacementArgument.ReplacementText?.Text ?? replacementArgument.Replacement.Value.Identifier;
            this.Access = access;
        }
        
        public Replacement(ForEachDirectiveSyntax forEachDirective, string access)
        {
            this.String = forEachDirective.IteratorReplacementText?.Text ?? forEachDirective.Iterator.Identifier;
            this.Access = access;
        }

        public string String { get; }
        
        public string Access { get; }
    }
}