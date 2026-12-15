//HintName: test_union-parent-descr_Dec.gen.cs
// Generated from {CurrentDirectory}union-parent-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_union_parent_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testUnionPrntDescrDecoder : NullDecoder<ItestUnionPrntDescr>
{
  public Number AsNumber { get; set; } = default!;

  internal static testUnionPrntDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntUnionPrntDescrDecoder : NullDecoder<ItestPrntUnionPrntDescr>
{
  public Number AsNumber { get; set; } = default!;

  internal static testPrntUnionPrntDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_union_parent_descrDecoders
{
  public static IDecoderRepositoryBuilder Addtest_union_parent_descrDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestUnionPrntDescr>(testUnionPrntDescrDecoder.Factory)
      .AddDecoder<ItestPrntUnionPrntDescr>(testPrntUnionPrntDescrDecoder.Factory);
}
