using APPLICATION.Abstractions;
using AutoMapper;
using MediatR;

namespace APPLICATION.Features.Lookup.Get;

public sealed class GetEntityByIdHandler<TEntity, TModel>(
    IRepository<TEntity> repository,
    IMapper mapper
) : IRequestHandler<GetEntityByIdQuery<TEntity, TModel>, TModel>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
{
    public async Task<TModel> Handle(
        GetEntityByIdQuery<TEntity, TModel> request,
        CancellationToken cancellationToken
    )
    {
        var entity = await repository.GetByIdAsync(request.id);
        return mapper.Map<TModel>(entity);
    }
}
