using GqlPlus.Modelling;
using GqlPlus.Resolving;
using Xunit;

namespace GqlPlus;

[Trait("Generate", "Html")]
public class ModellerRepositoryHtmlTests(ITestOutputHelper outputHelper)
{
  [Fact]
  public void Modellers()
    => ModellerRepoWrapper.WriteTree(outputHelper.ToLoggerFactory(),
      v => v.AddSchemaModellers());

  [Fact]
  public void Resolvers()
    => ResolverRepoWrapper.WriteTree(outputHelper.ToLoggerFactory(),
      v => v.AddSchemaResolvers());
}
