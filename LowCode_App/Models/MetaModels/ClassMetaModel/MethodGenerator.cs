using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LowCode_App.Models.MetaModels.MethodMetaModel;

namespace LowCode_App.Models.MetaModels.ClassMetaModel
{
    public class MethodGenerator
    {
        public string GenerateMethod(Method method)
        {
            var sb = new StringBuilder();
            
            // Сигнатура метода
            sb.Append(GetMethodAccess(method));
            sb.Append(' ');
            sb.Append(GetReturnType(method));
            sb.Append(' ');
            sb.Append(method.Name);
            sb.Append('(');
            sb.Append(GetMethodParameters(method));
            sb.Append(')');
            sb.AppendLine();
            
            // Начало тела метода
            sb.AppendLine("{");
            sb.AppendLine("    try");
            sb.AppendLine("    {");
            
            // Код метода
            if (!string.IsNullOrEmpty(method.Code))
            {
                var codeLines = method.Code.Split('\n');
                foreach (var line in codeLines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        sb.Append("        ");
                        sb.AppendLine(line.TrimEnd());
                    }
                }
            }
            
            sb.AppendLine("    }");
            
            // Обработка исключений
            var exceptionHandling = GetExceptionHandling(method);
            if (!string.IsNullOrEmpty(exceptionHandling))
            {
                var exceptionLines = exceptionHandling.Split('\n');
                foreach (var line in exceptionLines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        sb.Append("    ");
                        sb.AppendLine(line.TrimEnd());
                    }
                }
            }
            
            // Конец тела метода
            sb.AppendLine("}");
            
            return sb.ToString();
        }

        public string GetMethodAccess(Method method)
        {
            return method.AccessType.ToString().ToLower();
        }

        public string GetReturnType(Method method)
        {
            if (method.IsAsync)
            {
                return method.ReturnType != null ?
                    $"async Task<{GetTypeName(method.ReturnType)}>" :
                    "async Task";
            }
            else
            {
                return method.ReturnType != null ?
                    GetTypeName(method.ReturnType) :
                    "void";
            }
        }

        public string GetMethodParameters(Method method)
        {
            if (method.Parameters != null && method.Parameters.Length > 0)
            {
                var parameters = method.Parameters
                    .OrderBy(p => p.Modifier != ParameterModifier.None ? 0 : 1)
                    .ThenBy(p => p.DefaultValue != null ? 1 : 0)
                    .ThenBy(p => p.Name)
                    .Select(FormatParameter);
                
                return string.Join(", ", parameters);
            }
            return string.Empty;
        }

        public string FormatParameter(ParameterObject parameter)
        {
            var sb = new StringBuilder();
            
            string modifier = parameter.Modifier switch
            {
                ParameterModifier.Ref => "ref ",
                ParameterModifier.Out => "out ",
                ParameterModifier.In => "in ",
                ParameterModifier.Params => "params ",
                _ => ""
            };
            
            sb.Append(modifier);
            sb.Append(GetTypeName(parameter.Type));
            sb.Append(' ');
            sb.Append(parameter.Name);
            
            if (parameter.DefaultValue != null && parameter.Modifier == ParameterModifier.None)
            {
                sb.Append(" = ");
                sb.Append(FormatDefaultValue(parameter));
            }
            
            return sb.ToString();
        }

        public string GetExceptionHandling(Method method)
        {
            var sb = new StringBuilder();

            if (method.ExceptionHandlers != null && method.ExceptionHandlers.Length > 0)
            {
                foreach (var handler in method.ExceptionHandlers)
                {
                    sb.Append("catch (");
                    sb.Append(GetTypeName(handler.ExceptionType));
                    sb.AppendLine(" ex)");
                    sb.AppendLine("    {");
                    
                    if (handler.LogException)
                    {
                        sb.Append("        ");
                        sb.Append(GetExceptionLogStatement(method.Name, handler));
                        sb.AppendLine();
                    }
                    
                    if (!string.IsNullOrEmpty(handler.HandlerCode))
                    {
                        var handlerLines = handler.HandlerCode.Split('\n');
                        foreach (var line in handlerLines)
                        {
                            if (!string.IsNullOrWhiteSpace(line))
                            {
                                sb.Append("        ");
                                sb.AppendLine(line.TrimEnd());
                            }
                        }
                    }
                    
                    sb.AppendLine("    }");
                }
            }
            else if (method.RedirectException)
            {
                sb.AppendLine("catch (Exception ex)");
                sb.AppendLine("    {");
                
                var logStatement = GetMethodLogs(method);
                if (!string.IsNullOrEmpty(logStatement))
                {
                    sb.Append("        ");
                    sb.Append(logStatement);
                    sb.AppendLine();
                }
                
                sb.AppendLine("        throw;");
                sb.AppendLine("    }");
            }

            if (method.HasFinallyBlock && !string.IsNullOrEmpty(method.FinallyBlockCode))
            {
                sb.AppendLine("finally");
                sb.AppendLine("    {");
                
                var finallyLines = method.FinallyBlockCode.Split('\n');
                foreach (var line in finallyLines)
                {
                    if (!string.IsNullOrWhiteSpace(line))
                    {
                        sb.Append("        ");
                        sb.AppendLine(line.TrimEnd());
                    }
                }
                
                sb.AppendLine("    }");
            }

            return sb.ToString();
        }

        public string GetExceptionLogStatement(string methodName, ExceptionHandler handler)
        {
            var sb = new StringBuilder();
            sb.Append("Log.");
            sb.Append(handler.LogLevel.ToString());
            sb.Append("(ex, \"Произошла ошибка в ");
            sb.Append(methodName);
            sb.Append("\");");
            return sb.ToString();
        }

        public string GetMethodLogs(Method method)
        {
            if (method.LogEnabled && method.LogLevel.HasValue)
            {
                var sb = new StringBuilder();
                sb.Append("Log.");
                sb.Append(method.LogLevel.Value.ToString());
                sb.Append("(ex, \"Произошла ошибка в ");
                sb.Append(method.Name);
                sb.Append("\");");
                return sb.ToString();
            }
            return string.Empty;
        }

        public string GetTypeName(Type type)
        {
            if (type == typeof(string)) return "string";
            if (type == typeof(char)) return "char";
            if (type == typeof(int)) return "int";
            if (type == typeof(double)) return "double";
            if (type == typeof(float)) return "float";
            if (type == typeof(long)) return "long";
            if (type == typeof(bool)) return "bool";
            if (type == typeof(void)) return "void";
            if (type == typeof(DateTime)) return "DateTime";
            if (type == typeof(TimeSpan)) return "TimeSpan";
            if (type == typeof(Exception)) return "Exception";
            if (type == typeof(Guid)) return "Guid";
            
            return type.Name;
        }

        public string FormatDefaultValue(ParameterObject parameter)
        {
            if (!string.IsNullOrEmpty(parameter.DefaultValue))
            {
                return FormatCustomDefaultValue(parameter.Type, parameter.DefaultValue);
            }
            
            return GenerateDefaultValue(parameter.Type);
        }

        public string FormatCustomDefaultValue(Type type, string defaultValue)
        {
            if (type == typeof(string))
            {
                return $"\"{defaultValue}\"";
            }
            
            if (type == typeof(char))
            {
                return $"'{defaultValue}'";
            }
            
            if (defaultValue.Equals("null", StringComparison.OrdinalIgnoreCase))
            {
                return "null";
            }
            
            if (type == typeof(bool))
            {
                if (bool.TryParse(defaultValue, out bool result))
                {
                    return result.ToString().ToLower();
                }
                return "false";
            }
            
            if (type == typeof(int) || type == typeof(long) || type == typeof(double) || 
                type == typeof(float) || type == typeof(decimal))
            {
                if (IsValidNumber(defaultValue))
                {
                    return defaultValue;
                }
                return "0";
            }
            
            if (type.IsEnum)
            {
                try
                {
                    var enumValue = Enum.Parse(type, defaultValue);
                    return $"{type.Name}.{enumValue}";
                }
                catch
                {
                    return $"{type.Name}.{Enum.GetValues(type).GetValue(0)}";
                }
            }
            
            return defaultValue;
        }

        public string GenerateDefaultValue(Type type)
        {
            if (type == typeof(string)) return "string.Empty";
            if (type == typeof(int)) return "0";
            if (type == typeof(long)) return "0L";
            if (type == typeof(double)) return "0.0";
            if (type == typeof(float)) return "0.0f";
            if (type == typeof(decimal)) return "0.0m";
            if (type == typeof(bool)) return "false";
            if (type == typeof(char)) return "'\\0'";
            if (type == typeof(DateTime)) return "DateTime.MinValue";
            if (type == typeof(Guid)) return "Guid.Empty";
            if (type == typeof(TimeSpan)) return "TimeSpan.Zero";
            
            if (type.IsValueType)
            {
                return $"default({GetTypeName(type)})";
            }
            
            if (type.IsArray)
            {
                return $"Array.Empty<{GetTypeName(type.GetElementType()!)}>()";
            }
            
            if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>))
            {
                var itemType = type.GetGenericArguments()[0];
                return $"new List<{GetTypeName(itemType)}>()";
            }
            
            return "null";
        }

        public bool IsValidNumber(string value)
        {
            return double.TryParse(value, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out _);
        }
    }
}