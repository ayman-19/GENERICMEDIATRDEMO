using APPLICATION.Abstractions;
using MediatR;

namespace APPLICATION.Features.Lookup.Create;

public sealed record CreateEntityCommand<TEntity, TModel>(TModel Model) : IRequest<TModel>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker;
