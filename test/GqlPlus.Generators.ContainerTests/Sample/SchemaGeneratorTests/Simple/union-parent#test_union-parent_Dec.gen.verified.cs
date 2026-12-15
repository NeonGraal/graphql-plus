//HintName: test_union-parent_Dec.gen.cs
// Generated from {CurrentDirectory}union-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_union_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testUnionPrntDecoder : NullDecoder<ItestUnionPrnt>
{
  public String AsString { get; set; } = default!;

  internal static testUnionPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntUnionPrntDecoder : NullDecoder<ItestPrntUnionPrnt>
{
  public Number AsNumber { get; set; } = default!;

  internal static testPrntUnionPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_union_parentDecoders
{
  public static IDecoderRepositoryBuilder Addtest_union_parentDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestUnionPrnt>(testUnionPrntDecoder.Factory)
      .AddDecoder<ItestPrntUnionPrnt>(testPrntUnionPrntDecoder.Factory);
}
