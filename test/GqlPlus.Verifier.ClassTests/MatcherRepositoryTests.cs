using GqlPlus.Factories;
using GqlPlus.Matching;
using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus;

public class MatcherRepositoryTests
  : RepositoryTestBase<IMatcherRepository>
{
  [Fact]
  public void MatchEnum()
  {
    // Arrange
    Matcher<IAstEnum> enumFactory = Services()
      .GetService<IMatcherRepository>()
      .ShouldNotBeNull()
      .MatcherFor<IAstEnum>();

    IAstEnum type = A.Of<IAstEnum>();
    Map<IAstDescribed> types = [];
    IMessages errors = Messages.New;
    Map<string> enumValues = [];
    EnumContext context = new(types, errors, enumValues);

    // Act
    bool result = enumFactory.Matches(type, "Constraint", context);

    // Assert
    result.ShouldBeFalse();
  }

  protected override BaseRepositoryBuilder<IMatcherRepository>? Builder(IServiceProvider services)
    => services.GetService<MatcherRepositoryBuilder>();
  protected override void Configure(IServiceCollection services)
    => services.AddMatchers(b => b.AddSchemaMatchers());
}
