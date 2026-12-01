using Microsoft.CodeAnalysis.Text;

namespace Ourogen.Templates.Replacements
{
    internal class ReplacementMatch
    {
        public ReplacementMatch(TextSpan textSpan, string access)
        {
            this.TextSpan = textSpan;
            this.Access = access;
        }

        public TextSpan TextSpan { get; }
        
        public string Access { get; }
    }
}