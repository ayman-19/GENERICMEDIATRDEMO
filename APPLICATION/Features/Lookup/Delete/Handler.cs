using APPLICATION.Abstractions;
using MediatR;

namespace APPLICATION.Features.Lookup.Delete;

public sealed class DeleteEntityByIdHandler<TEntity, TModel>(IRepository<TEntity> repository)
    : IRequestHandler<DeleteEntityByIdCommand<TEntity, TModel>>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
{
    public async Task Handle(
        DeleteEntityByIdCommand<TEntity, TModel> request,
        CancellationToken cancellationToken
    )
    {
        await repository.DeleteAsync(request.id);
    }
}
