using InsightFlow.Application.Interfaces;
using InsightFlow.Common.Cqrs.Queries;
using InsightFlow.Domain.Common;
using Microsoft.AspNetCore.Http;

namespace InsightFlow.Application.Features.BlogPosts.Queries.GetAllBlogPostsCount;

public class GetAllBlogPostsCountQueryHandler : IQueryHandler<GetAllBlogPostsCountQuery, DomainResult<long>>
{
    private readonly IUnitOfWork _unitOfWork;

    public GetAllBlogPostsCountQueryHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<DomainResult<long>> HandleAsync(GetAllBlogPostsCountQuery request, CancellationToken cancellationToken)
    {
        var count = await _unitOfWork.BlogPostRepository.GetCountAsync(null, cancellationToken);

        return DomainResult<long>.CreateSuccess(null, StatusCodes.Status200OK, count);
    }
}