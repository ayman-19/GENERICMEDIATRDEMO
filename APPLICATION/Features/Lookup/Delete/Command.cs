using APPLICATION.Abstractions;
using MediatR;

namespace APPLICATION.Features.Lookup.Delete;

public sealed record DeleteEntityByIdCommand<TEntity, TModel>(int id) : IRequest
    where TEntity : class, IEntityMarker
    where TModel : class, IModelMarker;
