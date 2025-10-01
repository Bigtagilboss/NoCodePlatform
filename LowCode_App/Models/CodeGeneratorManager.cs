using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LowCode_App.Models.MetaModels.ClassMetaModel;
using LowCode_App.Models.MetaModels.MethodMetaModel;

namespace LowCode_App.Models
{
    public class CodeGeneratorManager
    {        
        private readonly MethodGenerator _methodGenerator;
        private readonly ClassGenerator _classGenerator;
        // private readonly ModelGenerator _modelGenerator;
        
        public CodeGeneratorManager()
        {
            _methodGenerator = new MethodGenerator();
            _classGenerator = new ClassGenerator();
            // _modelGenerator = new ModelGenerator();
        }
        
        public string GenerateCrudService(string entityName, ClassModel entityModel)
        {
            var sb = new StringBuilder();
            
            // Генерируем модель сущности
            // sb.AppendLine(_modelGenerator.GenerateModel(entityModel));
            sb.AppendLine();
            
            // Генерируем CRUD методы
            var crudMethods = GenerateCrudMethods(entityName, entityModel);
            
            // Генерируем сервисный класс
            var serviceClass = new ClassModel
            {
                Name = $"{entityName}Service",
                Methods = crudMethods
            };
            
            // sb.AppendLine(_classGenerator.GenerateClass(serviceClass));
            
            return sb.ToString();
        }
        
        private Method[] GenerateCrudMethods(string entityName, ClassModel entityModel)
        {
            // Генерация стандартных CRUD методов
            return new Method[]
            {
                // CreateCreateMethod(entityName),
                // CreateReadMethod(entityName),
                // CreateUpdateMethod(entityName),
                // CreateDeleteMethod(entityName)
            };
        }
    }

    internal class MethodInstruments
    {
    }
}