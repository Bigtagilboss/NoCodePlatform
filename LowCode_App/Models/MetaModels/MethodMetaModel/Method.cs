namespace LowCode_App.Models.MetaModels.MethodMetaModel
{
    public class Method
    {
        public required string Id { get; set; } = Guid.NewGuid().ToString();
        public required string Name { get; set; }
        public AccessType AccessType { get; set; } = AccessType.Private;
        public bool IsAsync { get; set; }
        public Type? ReturnType { get; set; } // null => void
        public ParameterObject[]? Parameters { get; set; }
        public bool LogEnabled { get; set; }
        public LogLevel? LogLevel { get; set; }
        public ExceptionHandler[] ExceptionHandlers { get; set; } = Array.Empty<ExceptionHandler>();
        public bool HasFinallyBlock { get; set; }
        public string? FinallyBlockCode { get; set; }
        public bool RedirectException { get; set; }
        public string? Code { get; set; } = "Console.WriteLine(\"HelloWorld!\");";
    }
    public class ParameterObject
    {
        public required Type Type { get; set; }
        public required string Name { get; set; }
        public string? DefaultValue { get; set; }
        public ParameterModifier Modifier { get; set; } = ParameterModifier.None;
    }    
    public enum ParameterModifier
    {
        None,
        Ref,
        Out,
        In,
        Params
    }
}