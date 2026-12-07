using System.Net.Http;

namespace AmazonCodecatalyst.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
