using MediatR;

namespace APPLICATION;

public class GenericHandler<T>(IRepository<T> repo)
    : IRequestHandler<GetAllQuery<T>, IEnumerable<T>>,
        IRequestHandler<GetByIdQuery<T>, T?>,
        IRequestHandler<CreateCommand<T>, T>,
        IRequestHandler<UpdateCommand<T>>,
        IRequestHandler<DeleteCommand<T>>
    where T : class
{
    public Task<IEnumerable<T>> Handle(
        GetAllQuery<T> request,
        CancellationToken cancellationToken
    ) => repo.GetAllAsync();

    public Task<T?> Handle(GetByIdQuery<T> request, CancellationToken cancellationToken) =>
        repo.GetByIdAsync(request.Id);

    public Task<T> Handle(CreateCommand<T> request, CancellationToken cancellationToken) =>
        repo.AddAsync(request.Entity);

    public Task Handle(UpdateCommand<T> request, CancellationToken cancellationToken) =>
        repo.UpdateAsync(request.Entity);

    public Task Handle(DeleteCommand<T> request, CancellationToken cancellationToken) =>
        repo.DeleteAsync(request.Id);
}
