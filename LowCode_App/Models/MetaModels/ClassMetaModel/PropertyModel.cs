using LowCode_App.Models.MetaModels.MethodMetaModel;

namespace LowCode_App.Models.MetaModels.ClassMetaModel
{
    public class PropertyModel
    {
        
        public required string Name { get; set; }
        public required Type Type { get; set; }
        public AccessType AccessType { get; set; } = AccessType.Public;
        public bool HasGetter { get; set; } = true;
        public bool HasSetter { get; set; } = true;
        public string? DefaultValue { get; set; }
    }
}