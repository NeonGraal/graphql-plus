using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;

namespace GqlPlus.Structures;

internal sealed class EncoderRepository(
  EncoderRepositoryBuilder builder,
  ILoggerFactory loggerFactory
) : BaseRepository<IEncoderRepository>(loggerFactory)
  , IEncoderRepository
{
  public Encoder<T>.D EncoderFor<T>([CallerMemberName] string callerName = "")
    => () => Cached<T, IEncoder<T>>(builder.Encoders, "encoder for " + callerName, this);

  private readonly ConcurrentDictionary<Type, IEnumerable<object>> _lists = new();

  public DeferList<TList>.D EncodersFor<TList>([CallerMemberName] string callerName = "")
    where TList : class
    => () => (IEnumerable<TList>)_lists.GetOrAdd(
      typeof(TList),
      _ => InstancesFor<TList>(builder.FactoriesFor<TList>(callerName), this));
}
