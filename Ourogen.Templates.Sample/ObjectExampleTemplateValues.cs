#if RENDER_TEMPLATES
namespace Ourogen.Templates.Sample
{
    internal class ObjectExampleTemplateValues : ObjectExampleTemplateRenderer.TemplateValuesBase
    {
        public static readonly ObjectExampleTemplateValues Instance = new ObjectExampleTemplateValues();

        private ObjectExampleTemplateValues()
        {
        }

        public override ObjectBase Object => ExampleObject.Instance;
        public override ForEachObjectsBase[] ForEachObjects => ExampleObjects.Instances;

        private sealed class ExampleObject : ObjectBase
        {
            public static readonly ObjectBase Instance = new ExampleObject();

            private ExampleObject()
            {
                this.ReplaceText = "Example object text";
                this.True = true;
                this.False = false;
            }

            public override string ReplaceText { get; }

            public override bool True { get; }

            public override bool False { get; }
        }

        private sealed class ExampleObjects : ForEachObjectsBase
        {
            public static readonly ForEachObjectsBase[] Instances =
            {
                new ExampleObjects("int", "ExampleInt", "123"),
                new ExampleObjects("string", "ExampleString", "\"Example String\""),
                new ExampleObjects("bool", "ExampleBool", "true")
            };

            private ExampleObjects(string type, string name, string value)
            {
                this.Type = type;
                this.Name = name;
                this.Value = value;
            }

            public override string Type { get; }

            public override string Name { get; }

            public override string Value { get; }
        }
    }
}
#endif