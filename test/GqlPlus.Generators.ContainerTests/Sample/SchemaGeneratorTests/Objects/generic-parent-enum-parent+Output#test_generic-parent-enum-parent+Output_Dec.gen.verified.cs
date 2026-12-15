//HintName: test_generic-parent-enum-parent+Output_Dec.gen.cs
// Generated from {CurrentDirectory}generic-parent-enum-parent+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_enum_parent_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumGnrcPrntEnumPrntOutpDecoder : NullDecoder<testEnumGnrcPrntEnumPrntOutp>
{
  public string gnrcPrntEnumPrntOutpParent { get; set; } = default!;
  public string gnrcPrntEnumPrntOutpLabel { get; set; } = default!;

  internal static testEnumGnrcPrntEnumPrntOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testParentGnrcPrntEnumPrntOutpDecoder : NullDecoder<testParentGnrcPrntEnumPrntOutp>
{
  public string gnrcPrntEnumPrntOutpParent { get; set; } = default!;

  internal static testParentGnrcPrntEnumPrntOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_parent_enum_parent_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_generic_parent_enum_parent_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumGnrcPrntEnumPrntOutp>(testEnumGnrcPrntEnumPrntOutpDecoder.Factory)
      .AddDecoder<testParentGnrcPrntEnumPrntOutp>(testParentGnrcPrntEnumPrntOutpDecoder.Factory);
}
