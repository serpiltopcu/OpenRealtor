using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Shared.Dto;
using Shared.Dto.General;
using Shared.Interfaces;

namespace Shared.Services
{
    public class StreamRequestService(
        ICurrentUserService currentUserService, IConfigSettingService configSettingService, ILogger<StreamRequestService> logger
            ) : IStreamRequestService
    {
        public async Task<DefaultResponse> POST(StreamRequestModel arg, CancellationToken cancellationToken, bool isAdt = false)
        {
            var requestUri = arg.Url + arg.SubUrl;
            try
            {
                var header = AddTokenHeaderFromCookie(currentUserService.GetBearerToken());

                logger.LogInformation("header:{header}", currentUserService.GetBearerToken());
                logger.LogInformation("uri:{requestUri}", requestUri);
                logger.LogInformation("data:{uri}", JsonSerializer.Serialize(arg.Data));

                using var _httpClient = CreateHttpClient(header, arg.Url);
                var response = await _httpClient.PostAsync(requestUri, new StringContent(JsonSerializer.Serialize(arg.Data),
    Encoding.UTF8, "application/json"), cancellationToken);
                logger.LogInformation("Response:{response}", response.StatusCode);
               
                    await AddLog(new AddLogInfoRequestModel()
                    {
                        ErrorMessage = "Request Status:" + response.StatusCode + ", Message: " + response.Content.ReadAsStringAsync(cancellationToken).Result,
                        RequestModel = JsonSerializer.Serialize(arg.Data),
                        MethodName = requestUri,
                        PatientId = arg.PatientId
                    }, cancellationToken);
               

                return new DefaultResponse()
                {
                    Success = response.IsSuccessStatusCode,
                    ResultText = await response.Content.ReadAsStringAsync(cancellationToken)
                };
            }
            catch (Exception ex)
            {
                logger.LogError("Exception:{response}", ex.InnerException?.Message ?? ex.Message);
                await AddLog(new AddLogInfoRequestModel()
                {
                    ErrorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message,
                    RequestModel = JsonSerializer.Serialize(arg.Data),
                    MethodName = requestUri,
                    PatientId = arg.PatientId
                }, cancellationToken);

                return new DefaultResponse()
                {
                    Success = false,
                    ResultText = ex.InnerException != null ? ex.InnerException.Message : ex.Message
                };
            }
        }

        public async Task<DefaultResponse> DELETE(StreamRequestModel arg, CancellationToken cancellationToken)
        {
            var requestUri = arg.Url + arg.SubUrl;
            try
            {
                var header = AddTokenHeaderFromCookie(currentUserService.GetBearerToken());
                using var _httpClient = CreateHttpClient(header, arg.Url);
                var response = await _httpClient.DeleteAsync(requestUri, cancellationToken);

                await AddLog(new AddLogInfoRequestModel()
                {
                    ErrorMessage = "Request Status:" + response.StatusCode + ", Message: " + response.Content.ReadAsStringAsync(cancellationToken).Result,
                    RequestModel = JsonSerializer.Serialize(arg.Data),
                    MethodName = requestUri,
                    PatientId = arg.PatientId
                }, cancellationToken);

                return new DefaultResponse()
                {
                    Success = response.IsSuccessStatusCode,
                    ResultText = await response.Content.ReadAsStringAsync(cancellationToken)
                };
            }
            catch (Exception ex)
            {
                await AddLog(new AddLogInfoRequestModel()
                {
                    ErrorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message,
                    RequestModel = JsonSerializer.Serialize(arg.Data),
                    MethodName = requestUri,
                    PatientId = arg.PatientId
                }, cancellationToken);

                return new DefaultResponse()
                {
                    Success = false,
                    ResultText = ex.InnerException != null ? ex.InnerException.Message : ex.Message
                };
            }
        }

        public async Task<string> GET(StreamRequestModel arg, CancellationToken cancellationToken)
        {
            var requestUri = arg.Url + arg.SubUrl;
            try
            {
                var header = AddTokenHeaderFromCookie(currentUserService.GetBearerToken());
                using var _httpClient = CreateHttpClient(header, arg.Url);
                var response = await _httpClient.GetStringAsync(requestUri, cancellationToken);

                await AddLog(new AddLogInfoRequestModel()
                {
                    ErrorMessage = "Response: " + response,
                    RequestModel = JsonSerializer.Serialize(arg.Data),
                    MethodName = requestUri,
                    PatientId = arg.PatientId
                }, cancellationToken);

                return response;
            }
            catch (Exception ex)
            {
                await AddLog(new AddLogInfoRequestModel()
                {
                    ErrorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message,
                    RequestModel = JsonSerializer.Serialize(arg.Data),
                    MethodName = requestUri,
                    PatientId = arg.PatientId
                }, cancellationToken);
                return null;
            }
        }

        public async Task<bool> POSTWithoutToken(StreamRequestModel arg, CancellationToken cancellationToken)
        {
            var requestUri = arg.Url + arg.SubUrl;
            try
            {
                using var _httpClient = CreateHttpClient(null, arg.Url);
                var response = await _httpClient.PostAsync(requestUri, new StringContent(JsonSerializer.Serialize(arg.Data),
                        Encoding.UTF8, "application/json"), cancellationToken);

                await AddLog(new AddLogInfoRequestModel()
                {
                    ErrorMessage = "Request Status:" + response.StatusCode + ", Message: " + response.Content.ReadAsStringAsync(cancellationToken).Result,
                    RequestModel = JsonSerializer.Serialize(arg.Data),
                    MethodName = requestUri,
                    PatientId = arg.PatientId
                }, cancellationToken);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                logger.LogError(ex.InnerException?.Message ?? ex.Message);
                await AddLog(new AddLogInfoRequestModel()
                {
                    ErrorMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message,
                    RequestModel = JsonSerializer.Serialize(arg.Data),
                    MethodName = requestUri,
                    PatientId = arg.PatientId
                }, cancellationToken);
                return false;
            }
        }

        public async Task<DefaultResponse> AddLog(AddLogInfoRequestModel arg, CancellationToken cancellationToken)
        {
            string url = $"{configSettingService.GetBaseUrl()}pm/integration/api/log/AddGeneralLog";
            var header = AddTokenHeaderFromCookie(currentUserService.GetBearerToken());
            using var _httpClient = CreateHttpClient(header, configSettingService.GetBaseUrl());
            await _httpClient.PostAsync(url, new StringContent(JsonSerializer.Serialize(arg),
                   Encoding.UTF8, "application/json"), cancellationToken);

            return DefaultResponse.Successful();
        }

        public async Task<bool> PUT(StreamRequestModel arg)
        {
            var requestUri = arg.Url + arg.SubUrl;

            try
            {
                var header = AddTokenHeaderFromCookie(currentUserService.GetBearerToken());
                using var _httpClient = CreateHttpClient(header, arg.Url);
                var response = await _httpClient.PostAsync(requestUri, new StringContent(JsonSerializer.Serialize(arg.Data),
    Encoding.UTF8, "application/json"));

                return response.IsSuccessStatusCode;
            }
            catch (Exception)
            {

                return false;
            }
        }

        private static HttpClient CreateHttpClient(Dictionary<string, string> headerParameters = null, string WebApiBaseUrl = null)
        {
            var client = new HttpClient { BaseAddress = new Uri(WebApiBaseUrl) };
            System.Net.ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls13;

            if (headerParameters == null) return client;

            foreach (var item in headerParameters)
            {
                client.DefaultRequestHeaders.Add(item.Key, item.Value.ToString());
            }
            return client;
        }

        private static Dictionary<string, string> AddTokenHeaderFromCookie(string authToken)
        {
            var headers = new Dictionary<string, string>
        {
            { "Authorization", authToken ?? "" }
        };
            return headers;
        }

    }
}
