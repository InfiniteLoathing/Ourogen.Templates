namespace Ourogen.Templates
{
    internal interface IHasTemplateValueType
    {
        TemplateType Type { get; }
        
        bool IsArray { get; }
    }
}