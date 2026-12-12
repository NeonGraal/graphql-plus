using GqlPlus.Ast.Schema;
using GqlPlus.Ast.Schema.Simple;
using GqlPlus.Factories;
using GqlPlus.Merging;
using Microsoft.Extensions.DependencyInjection;

namespace GqlPlus;

public class MergerRepositoryTests
  : RepositoryTestBase<IMergerRepository>
{
  [Fact]
  public void MergeAstEnums()
  {
    Services().GetService<IMergerRepository>()
        .ShouldNotBeNull()
        .AllMergersFor<IAstEnum>()()
        .ShouldNotBeNull()
        .ShouldBeEmpty();
  }

  [Fact]
  public void MergeDomains()
  {
    // Arrange
    MergerOne<IAstDomain> merger = Services()
      .GetService<IMergerRepository>()
      .ShouldNotBeNull()
      .MergerFor<IAstDomain>();

    IAstDomainRegex domainRegex1 = A.ItemRegex("Test1");
    IAstDomainRegex domainRegex2 = A.ItemRegex("Test2");
    IAstDomain domain1 = new AstDomain<DomainRegexAst, IAstDomainRegex>(AstNulls.At, "Test", DomainKind.String, [domainRegex1]);
    IAstDomain domain2 = A.Domain("Test", DomainKind.String, domainRegex2);

    // Act
    IEnumerable<IAstDomain> result = merger.ShouldNotBeNull()
      .Merge([domain1, domain2]);

    result.ShouldHaveSingleItem()
      .ShouldSatisfyAllConditions(
        d => d.Name.ShouldBe("Test"),
        d => d.DomainKind.ShouldBe(DomainKind.String));
  }

  protected override void Configure(IServiceCollection services)
    => services.AddMergers(b => b.AddSchemaMergers());
  protected override BaseRepositoryBuilder<IMergerRepository>? Builder(IServiceProvider services)
    => services.GetService<MergerRepositoryBuilder>();
}
