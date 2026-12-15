//HintName: test_union-same_Dec.gen.cs
// Generated from {CurrentDirectory}union-same.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_union_same;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testUnionSameDecoder : NullDecoder<ItestUnionSame>
{
  public Boolean AsBoolean { get; set; } = default!;

  internal static testUnionSameDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_union_sameDecoders
{
  public static IDecoderRepositoryBuilder Addtest_union_sameDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestUnionSame>(testUnionSameDecoder.Factory);
}
