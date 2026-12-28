using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Pay.Application.Responses
{
    public class ApiResponses<T>
    {
        public bool Success { get; init; }
        public int StatusCode { get; init; }
        public string Message { get; init; } = string.Empty;
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public T? Data { get; init; }
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public IDictionary<string, string[]>? Errors { get; init; }

        public static ApiResponses<T> Ok(T data, string message = "Procces finished successfully")
            => new()
            {
                Success = true,
                StatusCode = 200,
                Message = message,
                Data = data,
            };

        public static ApiResponses<T> Created(T data, string messager = "Produc created successfully")
            => new()
            {
                Success = true,
                StatusCode = 201,
                Message = messager,
                Data = data,
            };

        public static ApiResponses<T> NoContent(string messager = "")
            => new()
            {
                Success = true,
                StatusCode = 204,
                Message = messager,
            };


        public static ApiResponses<T> Error(string mensager, int statusCode, IDictionary<string, string[]> errors )
            => new()
            {
                Success = false,
                StatusCode = statusCode,
                Message = mensager,
                Errors = errors,
            };
    }

}
