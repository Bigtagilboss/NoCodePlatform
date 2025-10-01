namespace LowCode_App.Models.MetaModels.MethodMetaModel
{
    public class ExceptionHandler
    {        
        public Type ExceptionType { get; set; } = typeof(Exception);
        public string HandlerCode { get; set; } = "throw;";
        public bool LogException { get; set; } = true;
        public LogLevel LogLevel { get; set; } = LogLevel.Error;
    }
}