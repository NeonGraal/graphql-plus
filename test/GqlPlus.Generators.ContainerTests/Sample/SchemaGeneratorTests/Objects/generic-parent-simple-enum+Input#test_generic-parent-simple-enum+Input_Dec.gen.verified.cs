//HintName: test_generic-parent-simple-enum+Input_Dec.gen.cs
// Generated from {CurrentDirectory}generic-parent-simple-enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_simple_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcPrntSmplEnumInpDecoder : NullDecoder<ItestGnrcPrntSmplEnumInpObject>
{

  internal static testGnrcPrntSmplEnumInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldGnrcPrntSmplEnumInpDecoder<TRef>
{
  public TRef Field { get; set; } = default!;
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumGnrcPrntSmplEnumInpDecoder : NullDecoder<testEnumGnrcPrntSmplEnumInp>
{
  public string gnrcPrntSmplEnumInp { get; set; } = default!;

  internal static testEnumGnrcPrntSmplEnumInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_parent_simple_enum_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_generic_parent_simple_enum_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestGnrcPrntSmplEnumInpObject>(testGnrcPrntSmplEnumInpDecoder.Factory)
      .AddDecoder<testEnumGnrcPrntSmplEnumInp>(testEnumGnrcPrntSmplEnumInpDecoder.Factory);
}
