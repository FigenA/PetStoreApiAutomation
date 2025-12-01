using Newtonsoft.Json;
using RestSharp;
using System.Net;

namespace PetStoreApiAutomation.Core.Base
{
    public class ApiBaseClient
    {
        private readonly RestClient restClient;
        public ApiBaseClient()
        {
            var options = new RestClientOptions(ConfigManager.ApiUrl)
            {
                ThrowOnAnyError = false,
                Timeout = TimeSpan.FromSeconds(ConfigManager.TimeoutAsSeconds)
            };

            restClient = new RestClient(options);
        }
        protected RestResponse Get(string endpoint, Dictionary<string, string>? headers = null)
        {
            var request = GenerateRestRequest(endpoint, Method.Get, headers);
            var response = restClient.Execute(request);
            return response;
        }
        protected RestResponse Post(string endpoint, object body, Dictionary<string, string>? headers = null)
        {
            var request = GenerateRestRequest(endpoint, Method.Post, headers);
            request.AddBody(body);
            var response = restClient.Execute(request);
            return response;
        }

        protected RestResponse Put(string endpoint, object body, Dictionary<string, string>? headers = null)
        {
            var request = GenerateRestRequest(endpoint, Method.Put, headers);
            request.AddBody(body);
            return restClient.Execute(request);
        }
        protected RestResponse Delete(string endpoint, Dictionary<string, string>? headers = null)
        {
            var request = GenerateRestRequest(endpoint, Method.Delete, headers);
            return restClient.Execute(request);
        }
        protected RestResponse UploadFile(string endpoint, string filePath, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null)
        {
            var request = GenerateRestRequest(endpoint, Method.Post, headers, parameters);
            request.AddHeader("Content-Type", "multipart/form-data");
            request.AlwaysMultipartFormData = true;
            request.AddFile("file", filePath);
            return restClient.Execute(request);
        }

        protected RestResponse PostForm(string endpoint, Dictionary<string, string> formParams, Dictionary<string, string>? headers = null)
        {
            var request = GenerateRestRequest(endpoint, Method.Post, headers);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            foreach (var param in formParams)
            {
                request.AddParameter(param.Key, param.Value);
            }
            return restClient.Execute(request);
        }
        protected TResponse Deserialize<TResponse>(RestResponse response)
        {
            return JsonConvert.DeserializeObject<TResponse>(response.Content);
        }
        private RestRequest GenerateRestRequest(string endpoint, Method restMethod = Method.Get, Dictionary<string, string>? headers = null, Dictionary<string, string>? parameters = null)
        {
            var request = new RestRequest(endpoint, restMethod);
            request.AddHeader("Accept", "application/json");
            if (headers != null)
            {
                foreach (var header in headers)
                {
                    request.AddHeader(header.Key, header.Value);
                }
            }

            if (parameters != null)
            {
                foreach (var parameter in parameters)
                {
                    request.AddParameter(parameter.Key, parameter.Value);
                }
            }

            return request;
        }
    }
}
