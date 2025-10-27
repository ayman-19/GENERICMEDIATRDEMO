using MediatR;

namespace APPLICATION;

public record DeleteCommand<T>(int Id) : IRequest where T : class;
