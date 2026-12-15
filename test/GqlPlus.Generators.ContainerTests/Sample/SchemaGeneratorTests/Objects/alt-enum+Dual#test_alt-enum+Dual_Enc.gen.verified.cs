//HintName: test_alt-enum+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}alt-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_enum_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltEnumDualEncoder : IEncoder<ItestAltEnumDualObject>
{
  public IGqlpValue Encode(ItestAltEnumDualObject input)
    => new GqlpUnit();

  internal static testAltEnumDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumAltEnumDualEncoder : IEncoder<testEnumAltEnumDual>
{
  public IGqlpValue Encode(testEnumAltEnumDual input)
    => input.EncodeEnum("EnumAltEnumDual");

  internal static testEnumAltEnumDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_enum_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_enum_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltEnumDualObject>(testAltEnumDualEncoder.Factory)
      .AddEncoder<testEnumAltEnumDual>(testEnumAltEnumDualEncoder.Factory);
}
