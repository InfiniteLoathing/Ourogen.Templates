namespace Ourogen.Templates.Replacements
{
    internal class Replacement
    {
        public Replacement(string @string, string access)
        {
            this.String = @string;
            this.Access = access;
        }

        public string String { get; }
        
        public string Access { get; }
    }
}