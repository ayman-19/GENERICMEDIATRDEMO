using MediatR;

namespace APPLICATION;

public record GetAllQuery<T>() : IRequest<IEnumerable<T>> where T : class;
