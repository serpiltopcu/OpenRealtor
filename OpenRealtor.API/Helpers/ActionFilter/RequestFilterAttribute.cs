using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Primitives;
using Newtonsoft.Json;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Interfaces;
namespace OpenRealtor.API.Helpers.ActionFilter;

public class RequestFilterAttribute( ICurrentUserService currentUserService) : ActionFilterAttribute, IExceptionFilter
{
    public  void OnException(ExceptionContext context)
    {
        try
        {
            if (!context.ExceptionHandled)
            {
                var exceptionLog = PrepareExceptionLog(context);

#if DEBUG
                context.Result = new JsonResult(exceptionLog);
#else

                context.Result = new JsonResult(DefaultResponse.Failure("FailureRequest"));
#endif
            }
        }
        catch (Exception e)
        {
            Console.WriteLine(e.InnerException?.Message ?? e.Message);
        }
    }

    private ExceptionLogsModel PrepareExceptionLog(ExceptionContext context)
    {
        string requestBody;
        try
        {
            requestBody = GetExceptionRequestBody(context);
        }
        catch
        {
            requestBody = string.Empty;
        }

        var requestUrl = context?.HttpContext?.Request?.Path;
        var requestHost = context?.HttpContext?.Request?.Host;
        var headers = GetCookieFromHeader(context);

        var log = new ExceptionLogsModel()
        {
            RequestBody = requestBody,
            Path = requestUrl,
            RequestHost = requestHost?.Host,
            ClientIp = currentUserService.GetIpAddress(),
            CreateDate = DateTime.Now,
            Headers = headers,
            UserId = currentUserService.GetUserId().ToString(),
            FacilityId = currentUserService.GetFacilityId().ToString(),
            ExceptionMessage = context?.Exception?.Message,
            StackTrace = context?.Exception?.StackTrace,
            ExceptionObject = JsonConvert.SerializeObject(context?.Exception)
        };
        return log;
    }

    private static string GetCookieFromHeader(ExceptionContext context)
    {
        string cookie = string.Empty;
        try
        {
            var cookieHeader = context?.HttpContext?.Request?.Headers.Cookie;
            if (cookieHeader != (StringValues?)null)
            {
                cookie = cookieHeader.ToString();
            }
        }
        catch
        {
            cookie = string.Empty;
        }
        return cookie;
    }

    private static string GetExceptionRequestBody(ExceptionContext context)
    {
        string requestBody = "";
        if (context != null)
        {
            var request = context?.HttpContext?.Request;
            request.EnableBuffering();
            if (request != null)
            {
                request.Body.Position = 0;
                StreamReader stream = new StreamReader(request.Body);
                requestBody = stream.ReadToEndAsync().Result;
                request.Body.Position = 0;
            }
        }
        return requestBody;
    }
}
