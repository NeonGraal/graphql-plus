//HintName: test_category-alias_Enc.gen.cs
// Generated from {CurrentDirectory}category-alias.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_category_alias;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCtgrAliasEncoder : IEncoder<ItestCtgrAliasObject>
{
  public IGqlpValue Encode(ItestCtgrAliasObject input)
    => new GqlpUnit();

  internal static testCtgrAliasEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_category_aliasEncoders
{
  public static IEncoderRepositoryBuilder Addtest_category_aliasEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCtgrAliasObject>(testCtgrAliasEncoder.Factory);
}
