//HintName: test_output-parent-generic_Dec.gen.cs
// Generated from {CurrentDirectory}output-parent-generic.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_parent_generic;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumOutpPrntGnrcDecoder : NullDecoder<testEnumOutpPrntGnrc>
{
  public string prnt_outpPrntGnrc { get; set; } = default!;
  public string outpPrntGnrc { get; set; } = default!;

  internal static testEnumOutpPrntGnrcDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntOutpPrntGnrcDecoder : NullDecoder<testPrntOutpPrntGnrc>
{
  public string prnt_outpPrntGnrc { get; set; } = default!;

  internal static testPrntOutpPrntGnrcDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_output_parent_genericDecoders
{
  public static IDecoderRepositoryBuilder Addtest_output_parent_genericDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumOutpPrntGnrc>(testEnumOutpPrntGnrcDecoder.Factory)
      .AddDecoder<testPrntOutpPrntGnrc>(testPrntOutpPrntGnrcDecoder.Factory);
}
