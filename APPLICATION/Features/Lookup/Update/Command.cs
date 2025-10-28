using APPLICATION.Abstractions;
using MediatR;

namespace APPLICATION.Features.Lookup.Update;

public sealed record UpdateEntityCommand<TEntity, TModel>(TModel Model) : IRequest<TModel>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker;
