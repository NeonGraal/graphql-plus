//HintName: test_union-descr_Dec.gen.cs
// Generated from {CurrentDirectory}union-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_union_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testUnionDescrDecoder : NullDecoder<ItestUnionDescr>
{
  public Number AsNumber { get; set; } = default!;

  internal static testUnionDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_union_descrDecoders
{
  public static IDecoderRepositoryBuilder Addtest_union_descrDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestUnionDescr>(testUnionDescrDecoder.Factory);
}
