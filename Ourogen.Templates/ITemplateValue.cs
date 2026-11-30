namespace Ourogen.Templates
{
    // current: finalize name on this
    internal interface ITemplateValue
    {
        TemplateValueType Type { get; }
        
        bool IsArray { get; }
    }
}