namespace GqlPlus.Factories;

public abstract class BaseRepositoryBuilder<TRepo>
  : BaseFactory<TRepo>
  , IRepositoryBuilder<TRepo>
  where TRepo : IRepository
{
  public abstract IEnumerable<KeyValuePair<Type, Factory<object, TRepo>>> AllFactories { get; }

  public abstract KeyValuePair<Type, FactoryList>[] KeyedLists { get; }
}

public interface IRepositoryBuilder<TRepo>
  where TRepo : IRepository;
