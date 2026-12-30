using Microsoft.AspNetCore.Mvc;
using ShopProject.Application.Common;
using System.Net;

namespace ShopProject.Api.Extensions;

public static class ServiceResultHttpExtensions
{
    public static IActionResult ToActionResult<T>(
        this ServiceResult<T> result)
    {
        if (result.StatusCode == (int)HttpStatusCode.NoContent)
            return new NoContentResult();

        if (result.IsSuccess)
        {
            return new ObjectResult(result.Data)
            {
                StatusCode = result.StatusCode
            };
        }

        return new ObjectResult(new { message = result.Message })
        {
            StatusCode = result.StatusCode
        };
    }
}
