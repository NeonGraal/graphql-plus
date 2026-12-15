//HintName: test_generic-value+Input_Dec.gen.cs
// Generated from {CurrentDirectory}generic-value+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_value_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcValueInpDecoder : NullDecoder<ItestGnrcValueInpObject>
{

  internal static testGnrcValueInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefGnrcValueInpDecoder<TType>
{
  public TType Field { get; set; } = default!;
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumGnrcValueInpDecoder : NullDecoder<testEnumGnrcValueInp>
{
  public string gnrcValueInp { get; set; } = default!;

  internal static testEnumGnrcValueInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_value_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_generic_value_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestGnrcValueInpObject>(testGnrcValueInpDecoder.Factory)
      .AddDecoder<testEnumGnrcValueInp>(testEnumGnrcValueInpDecoder.Factory);
}
