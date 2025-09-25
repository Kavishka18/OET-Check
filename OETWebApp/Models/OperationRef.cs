namespace OETWebApp.Models
{
    public class OperationRef
    {
        public bool isOperated { get; set; }
        public string errorShow { get; set; }
        public string errorMessage { get; set; }
        public string exceptionDetail { get; set; }
        public object dataStack { get; set; }
    }
}
