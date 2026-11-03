using Humanizer;
using InsightFlow.Application.Interfaces;
using InsightFlow.Common.Constants;
using InsightFlow.Common.Cqrs.Queries;
using InsightFlow.Domain.Common;
using InsightFlow.Domain.Entities;
using Microsoft.AspNetCore.Http;

namespace InsightFlow.Application.Features.Users.Queries.GetUserIdByUserUuid;

public class GetUserIdByUserUuidQueryHandler : IQueryHandler<GetUserIdByUserUuidQuery, DomainResult<long?>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetUserIdByUserUuidQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DomainResult<long?>> HandleAsync(GetUserIdByUserUuidQuery request, CancellationToken cancellationToken)
    {
        var user = await _unitOfWork.UserRepository.GetOneAsync(
            user => user.Uuid == request.Uuid,
            disableTracking: true,
            cancellationToken: cancellationToken);

        if (user is not null)
        {
            return DomainResult<long?>.CreateSuccess(null, StatusCodes.Status200OK, user.Id);
        }

        var message = string.Format(
            StringConstants.EntityNotFoundByUuidTemplate,
            nameof(User).Humanize(LetterCasing.LowerCase),
            request.Uuid);

        return DomainResult<long?>.CreateFailure(message, StatusCodes.Status404NotFound);
    }
}