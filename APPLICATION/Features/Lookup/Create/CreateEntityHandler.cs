using APPLICATION.Abstractions;
using AutoMapper;
using MediatR;

namespace APPLICATION.Features.Lookup.Create;

public class CreateEntityHandler<TEntity, TModel>(IRepository<TEntity> repository, IMapper mapper)
    : IRequestHandler<CreateEntityCommand<TEntity, TModel>, TModel>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
{
    public async Task<TModel> Handle(
        CreateEntityCommand<TEntity, TModel> request,
        CancellationToken cancellationToken
    )
    {
        var entity = mapper.Map<TEntity>(request.Model);
        var createdEntity = await repository.AddAsync(entity);
        return mapper.Map<TModel>(createdEntity);
    }
}
