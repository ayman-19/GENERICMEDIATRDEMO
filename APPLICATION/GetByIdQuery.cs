using MediatR;

namespace APPLICATION;

public record GetByIdQuery<T>(int Id) : IRequest<T?> where T : class;
