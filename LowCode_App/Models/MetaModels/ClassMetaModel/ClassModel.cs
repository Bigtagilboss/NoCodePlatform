using LowCode_App.Models.MetaModels.MethodMetaModel;

namespace LowCode_App.Models.MetaModels.ClassMetaModel
{
    public class ClassModel
    {
        public required string Name { get; set; }
        public string Namespace { get; set; } = "Generated";
        public AccessType AccessType { get; set; } = AccessType.Public;
        public bool IsStatic { get; set; }
        public bool IsAbstract { get; set; }
        public bool IsPartial { get; set; }
        public string[]? BaseClasses { get; set; }
        public string[]? Interfaces { get; set; }
        public PropertyModel[]? Properties { get; set; }
        public Method[]? Methods { get; set; }
        public ConstructorModel[]? Constructors { get; set; }
        public FieldModel[]? Fields { get; set; }
        
    }
}