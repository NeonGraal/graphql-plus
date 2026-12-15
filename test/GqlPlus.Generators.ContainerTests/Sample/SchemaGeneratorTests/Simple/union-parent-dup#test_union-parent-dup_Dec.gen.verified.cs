//HintName: test_union-parent-dup_Dec.gen.cs
// Generated from {CurrentDirectory}union-parent-dup.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_union_parent_dup;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testUnionPrntDupDecoder : NullDecoder<ItestUnionPrntDup>
{
  public Number AsNumber { get; set; } = default!;

  internal static testUnionPrntDupDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntUnionPrntDupDecoder : NullDecoder<ItestPrntUnionPrntDup>
{
  public Number AsNumber { get; set; } = default!;

  internal static testPrntUnionPrntDupDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_union_parent_dupDecoders
{
  public static IDecoderRepositoryBuilder Addtest_union_parent_dupDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestUnionPrntDup>(testUnionPrntDupDecoder.Factory)
      .AddDecoder<ItestPrntUnionPrntDup>(testPrntUnionPrntDupDecoder.Factory);
}
