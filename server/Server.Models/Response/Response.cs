namespace Server.Models.Response
{
    public class Response
    {
        public string Status { get; set; } = string.Empty;
        public string? Message { get; set; }
    }

    public class Response<T> : Response
    {
        public T? Data { get; set; }

        public static Response<T> Success(T data, string message)
        {
            return new Response<T> 
            { 
                Data = data, 
                Message = message, 
                Status = "OK"
            };
        }

        public static Response<T> Fail (string message)
        {
            return new Response<T> 
            { 
                Message = message,
                Status = "Bad Request"
            };
        }
    }
}