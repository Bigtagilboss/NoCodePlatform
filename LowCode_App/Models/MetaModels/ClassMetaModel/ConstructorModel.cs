using LowCode_App.Models.MetaModels.MethodMetaModel;

namespace LowCode_App.Models.MetaModels.ClassMetaModel
{
    public class ConstructorModel
    {        
        public AccessType AccessType { get; set; } = AccessType.Public;
        public ParameterObject[]? Parameters { get; set; }
        public string? BaseConstructorCall { get; set; }
        public string? Code { get; set; }
    }
}