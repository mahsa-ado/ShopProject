using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace ShopProject.Application.Common
{
    public sealed class ServiceResult<T>
    {
        private ServiceResult(bool isSuccess, int statusCode, T? data, string? message)
        {
            IsSuccess = isSuccess;
            StatusCode = statusCode;
            Data = data;
            Message = message;
        }

        public bool IsSuccess { get; }
        public int StatusCode { get; }
        public T? Data { get; }
        public string? Message { get; }

        public static ServiceResult<T> Success(T data, string? message = null)
            => new(true, (int)HttpStatusCode.OK, data, message);

        public static ServiceResult<T> Created(T data, string? message = null)
            => new(true, (int)HttpStatusCode.Created, data, message);

        public static ServiceResult<T> NoContent()
            => new(true, (int)HttpStatusCode.NoContent, default, null);

        public static ServiceResult<T> BadRequest(string message)
            => new(false, (int)HttpStatusCode.BadRequest, default, message);

        public static ServiceResult<T> NotFound(string message)
            => new(false, (int)HttpStatusCode.NotFound, default, message);

        public static ServiceResult<T> Unauthorized(string message)
           => new(false, (int)HttpStatusCode.Unauthorized, default, message);

        public static ServiceResult<T> Forbidden(string? message )
            => new(false, (int)HttpStatusCode.Forbidden, default, message);

        public IActionResult ToActionResult()
        {
            if (StatusCode == (int)HttpStatusCode.NoContent)
            {
                return new NoContentResult();
            }

            if (IsSuccess)
            {
                return new ObjectResult(Data)
                {
                    StatusCode = StatusCode
                };
            }

            return new ObjectResult(new { message = Message })
            {
                StatusCode = StatusCode
            };
        }
    }
}
