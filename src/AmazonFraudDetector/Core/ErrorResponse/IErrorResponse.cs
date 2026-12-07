using System.Threading;
using System.Threading.Tasks;
using AmazonFraudDetector.Core.Models;

namespace AmazonFraudDetector.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
