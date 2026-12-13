using System.Runtime.CompilerServices;
using GqlPlus.Decoding;
using Microsoft.Extensions.Logging;

namespace GqlPlus.Encoding;

internal sealed class EncoderRepoWrapper(
  IEncoderRepository repo
) : RepositoryWrapperBase<IEncoderRepository, EncoderRepoWrapper>(repo)
  , IEncoderRepository
{
  protected override IEncoderRepository Wrapper => this;

  public ILoggerFactory LoggerFactory => repo.LoggerFactory;

  public static void WriteTree(ComponentFixture fixture)
  {
    EncoderRepoWrapper wrapper = new(fixture.GetService<IEncoderRepository>());
    wrapper.WriteFactories("Encoder", fixture.GetService<IEncoderRepositoryBuilder>());
  }

  public Encoder<T>.D EncoderFor<T>([CallerMemberName] string callerName = "")
    => AddRelationship<T>(callerName)
      .EncoderFor<T>(callerName);
  public DeferList<TList>.D EncodersFor<TList>([CallerMemberName] string callerName = "")
    where TList : class
    => AddRelationship<TList>(callerName)
      .EncodersFor<TList>(callerName);
}
