using LowCode_App.Models.MetaModels.MethodMetaModel;

namespace LowCode_App.Models.MetaModels.ClassMetaModel
{
    public class FieldModel
    {        
        public required string Name { get; set; }
        public required Type Type { get; set; }
        public AccessType AccessType { get; set; } = AccessType.Private;
        public bool IsReadonly { get; set; }
        public string? DefaultValue { get; set; }
    }
}