using InsightFlow.Common.Results;

namespace InsightFlow.Common.Cqrs.Commands;

public abstract class BaseCommand : ICommand<DomainResult>;

public abstract class BaseCommand<TResult> : ICommand<DomainResult<TResult>>;