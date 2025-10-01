

using System.Text;
using LowCode_App.Models.MetaModels.ClassMetaModel;

namespace LowCode_App.Models.MetaModels.MethodMetaModel
{
    public class ClassGenerator
    {
        private readonly MethodGenerator methodGenerator = new MethodGenerator();
        string GenerateClass(ClassModel classModel)
        {
            var sb = new StringBuilder();
            
            // Using directives
            sb.AppendLine("using System;");
            sb.AppendLine("using System.Collections.Generic;");
            sb.AppendLine("using System.Linq;");
            sb.AppendLine();
            
            // Namespace
            if (!string.IsNullOrEmpty(classModel.Namespace))
            {
                sb.AppendLine($"namespace {classModel.Namespace}");
                sb.AppendLine("{");
            }
            
            // Class declaration
            sb.Append($"{GetAccessType(classModel.AccessType)} ");
            if (classModel.IsStatic) sb.Append("static ");
            if (classModel.IsAbstract) sb.Append("abstract ");
            if (classModel.IsPartial) sb.Append("partial ");
            sb.Append($"class {classModel.Name}");
            
            // Base classes and interfaces
            var inheritance = new List<string>();
            if (classModel.BaseClasses != null) inheritance.AddRange(classModel.BaseClasses);
            if (classModel.Interfaces != null) inheritance.AddRange(classModel.Interfaces);
            
            if (inheritance.Any())
            {
                sb.Append($" : {string.Join(", ", inheritance)}");
            }
            
            sb.AppendLine();
            sb.AppendLine("{");
            
            // Fields
            if (classModel.Fields != null)
            {
                foreach (var field in classModel.Fields)
                {
                    sb.AppendLine(GenerateField(field));
                }
                sb.AppendLine();
            }
            
            // Properties
            if (classModel.Properties != null)
            {
                foreach (var property in classModel.Properties)
                {
                    sb.AppendLine(GenerateProperty(property));
                }
                sb.AppendLine();
            }
            
            // Constructors
            if (classModel.Constructors != null)
            {
                foreach (var constructor in classModel.Constructors)
                {
                    sb.AppendLine(GenerateConstructor(classModel.Name, constructor));
                }
                sb.AppendLine();
            }
            
            // Methods
            if (classModel.Methods != null)
            {
                foreach (var method in classModel.Methods)
                {
                    sb.AppendLine(GenerateMethod(method));
                }
            }
            
            sb.AppendLine("}");
            
            if (!string.IsNullOrEmpty(classModel.Namespace))
            {
                sb.AppendLine("}");
            }
            
            return sb.ToString();
        }

        private string? GenerateMethod(Method method)
        {
            throw new NotImplementedException();
        }

        string GenerateField(FieldModel field)
        {
            var access = GetAccessType(field.AccessType);
            var readonlyStr = field.IsReadonly ? "readonly " : "";
            var defaultValue = !string.IsNullOrEmpty(field.DefaultValue) ? 
                $" = {methodGenerator.FormatDefaultValue(field.Type, field.DefaultValue)}" : "";
            
            return $"    {access} {readonlyStr}{GetTypeName(field.Type)} {field.Name}{defaultValue};";
        }

        string GenerateProperty(PropertyModel property)
        {
            var access = GetAccessType(property.AccessType);
            var getter = property.HasGetter ? "get; " : "";
            var setter = property.HasSetter ? "set; " : "";
            var defaultValue = !string.IsNullOrEmpty(property.DefaultValue) ? 
                $" = {FormatDefaultValue(property.Type, property.DefaultValue)}" : "";
            
            return $"    {access} {GetTypeName(property.Type)} {property.Name} {{ {getter}{setter}}}{defaultValue}";
        }

        string GenerateConstructor(string className, ConstructorModel constructor)
        {
            var access = GetAccessType(constructor.AccessType);
            var parameters = constructor.Parameters != null ? 
                GetMethodParameters(new Method { Parameters = constructor.Parameters }) : "";
            var baseCall = !string.IsNullOrEmpty(constructor.BaseConstructorCall) ? 
                $" : {constructor.BaseConstructorCall}" : "";
            
            return $"    {access} {className}({parameters}){baseCall}\n    {{\n        {constructor.Code ?? ""}\n    }}";
        }

        string GetAccessType(AccessType accessType)
        {
            return accessType.ToString().ToLower();
        }
    }
}