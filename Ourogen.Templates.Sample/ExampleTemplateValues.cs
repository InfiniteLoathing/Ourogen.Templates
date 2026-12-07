#if RENDER_TEMPLATES
namespace Ourogen.Templates.Sample
{
    internal sealed class ExampleTemplateValues : ExampleTemplateRenderer.TemplateValuesBase
    {
        public static ExampleTemplateValues Instance = new ExampleTemplateValues();

        private ExampleTemplateValues()
        {
            this.ReplaceText = "This text was replaced";
            this.True = true;
            this.False = false;
            this.ForEachTexts = new[] { "First replacement", "Second replacement", "Third replacement" };
        }

        public override string ReplaceText { get; }
        public override bool True { get; }
        public override bool False { get; }
        public override string[] ForEachTexts { get; }
    }
}
#endif