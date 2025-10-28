using APPLICATION.Abstractions;
using AutoMapper;
using MediatR;

namespace APPLICATION.Features.Lookup.Update;

public class UpdateEntityHandler<TEntity, TModel>(IRepository<TEntity> repository, IMapper mapper)
    : IRequestHandler<UpdateEntityCommand<TEntity, TModel>, TModel>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker
{
    public async Task<TModel> Handle(
        UpdateEntityCommand<TEntity, TModel> request,
        CancellationToken cancellationToken
    )
    {
        var prop = typeof(TModel).GetProperty("Id");
        var id = (int)prop!.GetValue(request.Model)!;

        var existingEntity = await repository.GetByIdAsync(id);

        mapper.Map(request.Model, existingEntity);

        await repository.UpdateAsync(existingEntity);

        return mapper.Map<TModel>(existingEntity);
    }
}
