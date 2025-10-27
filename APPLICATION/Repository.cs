namespace APPLICATION;

public class Repository<T> : IRepository<T> where T : class
{
	private readonly List<T> _items = new();

	public Task<IEnumerable<T>> GetAllAsync() => Task.FromResult(_items.AsEnumerable());

	public Task<T?> GetByIdAsync(int id)
	{
		var prop = typeof(T).GetProperty("Id");
		var item = _items.FirstOrDefault(x => (int)prop!.GetValue(x)! == id);
		return Task.FromResult(item);
	}

	public Task<T> AddAsync(T entity)
	{
		_items.Add(entity);
		return Task.FromResult(entity);
	}

	public Task UpdateAsync(T entity)
	{
		var prop = typeof(T).GetProperty("Id");
		var id = (int)prop!.GetValue(entity)!;
		var existing = _items.FirstOrDefault(x => (int)prop.GetValue(x)! == id);
		if (existing != null)
		{
			_items.Remove(existing);
			_items.Add(entity);
		}
		return Task.CompletedTask;
	}

	public Task DeleteAsync(int id)
	{
		var prop = typeof(T).GetProperty("Id");
		var existing = _items.FirstOrDefault(x => (int)prop!.GetValue(x)! == id);
		if (existing != null)
			_items.Remove(existing);
		return Task.CompletedTask;
	}
}
