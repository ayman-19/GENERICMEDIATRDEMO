using MediatR;

namespace APPLICATION;

public record UpdateCommand<T>(T Entity) : IRequest where T : class;
