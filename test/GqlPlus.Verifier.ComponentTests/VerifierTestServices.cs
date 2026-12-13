using GqlPlus.Parsing;
using GqlPlus.Verifying;
using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus;

public sealed class VerifierTestServices : IConfiguresServices
{
  public static IServiceCollection Configure(IServiceCollection services)
    => MatcherTestServices.Configure(services)
      .AddParsers(b => b
        .AddOperationParsers())
      .AddVerifiers(b => b
        .AddSchemaVerifiers()
        .AddOperationVerifiers());
}

public sealed class OperationVerifierTestServices : IConfiguresServices
{
  public static IServiceCollection Configure(IServiceCollection services)
    => MatcherTestServices.Configure(services)
      .AddParsers(b => b.AddOperationParsers())
      .AddVerifiers(b => b.AddOperationVerifiers());
}

public sealed class SchemaVerifierTestServices : IConfiguresServices
{
  public static IServiceCollection Configure(IServiceCollection services)
    => MatcherTestServices.Configure(services)
      .AddVerifiers(b => b.AddSchemaVerifiers());
}
