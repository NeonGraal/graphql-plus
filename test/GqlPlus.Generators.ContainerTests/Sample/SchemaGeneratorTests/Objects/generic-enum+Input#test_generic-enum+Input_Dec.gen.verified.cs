//HintName: test_generic-enum+Input_Dec.gen.cs
// Generated from {CurrentDirectory}generic-enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcEnumInpDecoder : NullDecoder<ItestGnrcEnumInpObject>
{

  internal static testGnrcEnumInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefGnrcEnumInpDecoder<TType>
{
  public TType Field { get; set; } = default!;
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumGnrcEnumInpDecoder : NullDecoder<testEnumGnrcEnumInp>
{
  public string gnrcEnumInp { get; set; } = default!;

  internal static testEnumGnrcEnumInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_enum_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_generic_enum_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestGnrcEnumInpObject>(testGnrcEnumInpDecoder.Factory)
      .AddDecoder<testEnumGnrcEnumInp>(testEnumGnrcEnumInpDecoder.Factory);
}
