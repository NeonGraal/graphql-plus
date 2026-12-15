using System.Runtime.CompilerServices;
using Microsoft.Extensions.Logging;

namespace GqlPlus.Decoding;

internal sealed class DecoderRepoWrapper(
  IDecoderRepository repo
) : RepositoryWrapperBase<IDecoderRepository, DecoderRepoWrapper>(repo)
  , IDecoderRepository
{
  protected override IDecoderRepository Wrapper => this;

  public ILoggerFactory LoggerFactory => repo.LoggerFactory;

  public static void WriteTree(ComponentFixture fixture)
  {
    DecoderRepoWrapper wrapper = new(fixture.GetService<IDecoderRepository>());
    wrapper.WriteFactories("Decoder", fixture.GetService<IDecoderRepositoryBuilder>());
  }

  public Decoder<T>.D DecoderFor<T>([CallerMemberName] string callerName = "")
    => AddRelationship<T>(callerName)
      .DecoderFor<T>(callerName);
  public Decoder<TBase>.D DecoderFor<TDecoder, TBase>(string callerName)
    where TDecoder : class, IDecoder<TBase>
    => AddRelationship<TDecoder>(callerName)
    .DecoderFor<TDecoder, TBase>(callerName);
}
