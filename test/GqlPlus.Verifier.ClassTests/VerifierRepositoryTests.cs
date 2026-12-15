using GqlPlus.Ast.Operation;
using GqlPlus.Factories;
using GqlPlus.Matching;
using GqlPlus.Merging;
using GqlPlus.Verifying;
using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus;

public class VerifierRepositoryTests
  : RepositoryTestBase<IVerifierRepository>
{
  [Fact]
  public void VerifyOperation()
  {
    // Arrange
    Verifier<IAstOperation> verifier = Services()
      .GetService<IVerifierRepository>()
      .ShouldNotBeNull()
      .VerifierFor<IAstOperation>();

    IAstOperation operation = A.Identified<IAstOperation>("operation");
    IMessages errors = Messages.New;

    // Act
    verifier.Verify(operation, errors);

    // Assert
    errors.ShouldBeEmpty();
  }

  [Fact]
  public void VerifySchema()
  {
    // Arrange
    Verifier<IAstSchema> verifier = Services()
      .GetService<IVerifierRepository>()
      .ShouldNotBeNull()
      .VerifierFor<IAstSchema>();

    IAstSchema schema = A.Error<IAstSchema>();
    IMessages errors = Messages.New;

    // Act
    verifier.Verify(schema, errors);

    // Assert
    errors.ShouldBeEmpty();
  }

  protected override BaseRepositoryBuilder<IVerifierRepository>? Builder(IServiceProvider services)
    => services.GetService<VerifierRepositoryBuilder>();
  protected override void Configure(IServiceCollection services)
    => services.AddVerifiers(v => v
        .AddSchemaVerifiers()
        .AddOperationVerifiers())
      .AddMatchers(b => { })
      .AddMergers(b => { });
}
