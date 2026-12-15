//HintName: test_union-alias_Dec.gen.cs
// Generated from {CurrentDirectory}union-alias.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_union_alias;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testUnionAliasDecoder : NullDecoder<ItestUnionAlias>
{
  public Boolean AsBoolean { get; set; } = default!;
  public Number AsNumber { get; set; } = default!;

  internal static testUnionAliasDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_union_aliasDecoders
{
  public static IDecoderRepositoryBuilder Addtest_union_aliasDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestUnionAlias>(testUnionAliasDecoder.Factory);
}
