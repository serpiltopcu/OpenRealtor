using Shared.Localizations;

namespace Shared.Dto;


public class DefaultResponse<T> : DefaultResponseBase
{
    public T Result { get; set; }
    public static DefaultResponse<T> Successful() => new() { Success = true, ResultText = _loc.GetStringJson("Success") };
    public static DefaultResponse<T> Successful(T data) => new() { Success = true, ResultText = _loc.GetStringJson("Success"), Result = data };
    public static DefaultResponse<T> Successful(T data, string resultText) => new() { Success = true, ResultText = _loc.GetStringJson(resultText), Result = data };
    public static DefaultResponse<T> SuccessfulWithCustomText(T data, string resultText) => new() { Success = true, ResultText = resultText, Result = data };
    public static DefaultResponse<T> FailureText(string resultMessage) => new() { Success = false, ResultText = resultMessage };
    public static DefaultResponse<T> Failure(string resultMessage) => new() { Success = false, ResultText = _loc.GetStringJson(resultMessage) };
    public static DefaultResponse<T> Failure(string resultMessage, T data) => new() { Success = false, ResultText = _loc.GetStringJson(resultMessage), Result = data };
}

public class DefaultResponse : DefaultResponseBase
{
    public int Result { get; set; }
    public static DefaultResponse Successful() => new() { Success = true, ResultText = _loc.GetStringJson("Success"), Result = 1 };
    public static DefaultResponse Successful(string resultText) => new() { Success = true, ResultText = _loc.GetStringJson(resultText), Result = 1 };
    public static DefaultResponse Successful(string integrationKey = null, long? integrationId = null) => new() { Success = true, ResultText = _loc.GetStringJson("Success"), Result = 1 };
    public static DefaultResponse SuccessfulWithCustomText(string resultText) => new() { Success = true, ResultText = resultText, Result = 1 };
    public static DefaultResponse Failure()
    {
        throw new NotImplementedException();
    }
    public static DefaultResponse Failure(string resultMessage) => new() { Success = false, ResultText = _loc.GetStringJson(resultMessage), Result = 0 };
    public static DefaultResponse FailureText(string resultMessage) => new() { Success = false, ResultText = resultMessage };
    public static DefaultResponse FailureText(string resultMessage, int statusCode = 0) => new() { Success = false, ResultText = resultMessage, Result = statusCode };
}

public class DefaultResponseBase
{
    protected static readonly JsonStringLocalizer _loc = new();
    public bool Success { get; set; }
    public string ResultText { get; set; }
}


public class DefaultResponseWithTotalCount<T> : DefaultResponseBase
{
    public T Result { get; set; }
    public int? TotalCount { get; set; }
    public static DefaultResponseWithTotalCount<T> Successful() => new() { Success = true, ResultText = _loc.GetStringJson("Success") };
    public static DefaultResponseWithTotalCount<T> Successful(T data) => new() { Success = true, ResultText = _loc.GetStringJson("Success"), Result = data };
    public static DefaultResponseWithTotalCount<T> Successful(T data, int? recordCount) => new() { Success = true, ResultText = _loc.GetStringJson("Success"), Result = data, TotalCount = recordCount };
    public static DefaultResponseWithTotalCount<T> Successful(T data, string resultText, int? recordCount) => new() { Success = true, ResultText = _loc.GetStringJson(resultText), Result = data, TotalCount = recordCount };
    public static DefaultResponseWithTotalCount<T> Failure(string resultMessage) => new() { Success = false, ResultText = resultMessage };
    public static DefaultResponseWithTotalCount<T> Failure(string resultMessage, T data) => new() { Success = false, ResultText = _loc.GetStringJson(resultMessage), Result = data };
}