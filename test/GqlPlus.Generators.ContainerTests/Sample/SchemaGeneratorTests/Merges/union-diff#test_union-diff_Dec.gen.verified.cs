//HintName: test_union-diff_Dec.gen.cs
// Generated from {CurrentDirectory}union-diff.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_union_diff;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testUnionDiffDecoder : NullDecoder<ItestUnionDiff>
{
  public Boolean AsBoolean { get; set; } = default!;
  public Number AsNumber { get; set; } = default!;

  internal static testUnionDiffDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_union_diffDecoders
{
  public static IDecoderRepositoryBuilder Addtest_union_diffDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestUnionDiff>(testUnionDiffDecoder.Factory);
}
