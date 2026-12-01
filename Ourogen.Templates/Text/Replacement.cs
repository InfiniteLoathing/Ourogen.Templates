namespace Ourogen.Templates.Text
{
    internal class Replacement
    {
        public Replacement(string find, string replace)
        {
            this.Find = find;
            this.Replace = replace;
        }

        public string Find { get; }
        
        public string Replace { get; }
    }
}