using System.Threading;
using System.Threading.Tasks;
using AmazonCloudtrail.Core.Models;

namespace AmazonCloudtrail.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
