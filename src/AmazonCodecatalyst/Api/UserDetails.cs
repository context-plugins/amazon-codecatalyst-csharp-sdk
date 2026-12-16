using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using AmazonCodecatalyst.Core;
using AmazonCodecatalyst.Core.Exceptions;
using AmazonCodecatalyst.Core.Models;
using AmazonCodecatalyst.Core.Request;
using AmazonCodecatalyst.Core.Response;
using AmazonCodecatalyst.Errors;
using AmazonCodecatalyst.Models;
using AmazonCodecatalyst.Requests.UserDetails;

namespace AmazonCodecatalyst.Api;

public sealed class UserDetails
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    internal UserDetails(RawClient rawClient, Server server, AuthSchemes auth)
    {
        _rawClient = rawClient;
        _server = server;
        _auth = auth;
    }

    /// <summary>
    /// Get User Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="GetUserDetailsResponse"/> instance.</returns>
    /// <exception cref="ApiException{TError}"> of <see cref="GetUserDetailsError"/> when the server returns an error response.</exception>
    /// <remarks>
    /// Returns information about a user.
    /// </remarks>
    public Task<GetUserDetailsResponse> GetUserDetails(GetUserDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.Execute(
            _server.Default("/userDetails"),
            [],
            [new Param("id", request.Id), new Param("userName", request.UserName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetUserDetailsResponse>(),
            GetUserDetailsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);

    /// <summary>
    /// Get User Details
    /// </summary>
    /// <param name="request">The operation's inputs</param>
    /// <param name="requestOptions">Per-request options that change the timeout, the number of retries, the headers, the log level or the hooks for this call</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A <see cref="Task{TResult}"/> of <see cref="ApiResult{T1, T2}"/> of <see cref="GetUserDetailsResponse"/> of <see cref="GetUserDetailsError"/> instance.</returns>
    /// <remarks>
    /// Returns information about a user.
    /// </remarks>
    public Task<ApiResult<GetUserDetailsResponse, GetUserDetailsError>> GetUserDetailsAsResult(GetUserDetailsRequest request,
        RequestOptions? requestOptions = null,
        CancellationToken cancellationToken = default) =>
        _rawClient.ExecuteResult(
            _server.Default("/userDetails"),
            [],
            [new Param("id", request.Id), new Param("userName", request.UserName)],
            [],
            HttpMethod.Get,
            EmptyBody.Instance,
            JsonResponse.Create<GetUserDetailsResponse>(),
            GetUserDetailsError.Response,
            _auth.Sigv4,
            requestOptions,
            cancellationToken);
}
