namespace GqlPlus.Structures;

internal sealed class DecoderRepositoryBuilder
  : BaseRepositoryBuilder<IDecoderRepository>
  , IDecoderRepositoryBuilder
{
  internal readonly FactoryDict Decoders = [];

  public override IEnumerable<KeyValuePair<Type, Factory<object, IDecoderRepository>>> AllFactories
    => Decoders;
  public override KeyValuePair<Type, FactoryList>[] KeyedLists => [];

  public IDecoderRepositoryBuilder AddDecoder<T>(Factory<IDecoder<T>, IDecoderRepository> factory)
    => this.FluentAction(b => b.Decoders[typeof(T)] = factory);

  IDecoderRepositoryBuilder IDecoderRepositoryBuilder.AddDecoder<TDecoder, TBase>(Factory<TDecoder, IDecoderRepository> factory)
    => this.FluentAction(b => b.Decoders[typeof(TDecoder)] = factory);
}
