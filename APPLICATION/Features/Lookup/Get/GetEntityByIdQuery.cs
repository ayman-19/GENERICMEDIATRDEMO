using APPLICATION.Abstractions;
using MediatR;

namespace APPLICATION.Features.Lookup.Get;

public sealed record GetEntityByIdQuery<TEntity, TModel>(int id) : IRequest<TModel>
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker;
