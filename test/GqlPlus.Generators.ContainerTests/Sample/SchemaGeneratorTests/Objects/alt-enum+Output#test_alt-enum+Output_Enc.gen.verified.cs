//HintName: test_alt-enum+Output_Enc.gen.cs
// Generated from {CurrentDirectory}alt-enum+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltEnumOutpEncoder : IEncoder<ItestAltEnumOutpObject>
{
  public IGqlpValue Encode(ItestAltEnumOutpObject input)
    => new GqlpUnit();

  internal static testAltEnumOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumAltEnumOutpEncoder : IEncoder<testEnumAltEnumOutp>
{
  public IGqlpValue Encode(testEnumAltEnumOutp input)
    => input.EncodeEnum("EnumAltEnumOutp");

  internal static testEnumAltEnumOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_enum_OutputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_enum_OutputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltEnumOutpObject>(testAltEnumOutpEncoder.Factory)
      .AddEncoder<testEnumAltEnumOutp>(testEnumAltEnumOutpEncoder.Factory);
}
