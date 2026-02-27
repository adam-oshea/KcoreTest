namespace KcoreApp1TestAzureFunction.Models
{

    public class ApiResponse<T>
    {
        public string Status { get; set; } = "success";
        public string Message { get; set; } = "OK";
        public T? Data { get; set; }
    }

}
