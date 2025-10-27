using MediatR;

namespace APPLICATION;

public record CreateCommand<T>(T Entity) : IRequest<T> where T : class;
