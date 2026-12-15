//HintName: test_alt-enum+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}alt-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_enum_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testAltEnumDualDecoder : NullDecoder<ItestAltEnumDualObject>
{

  internal static testAltEnumDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testEnumAltEnumDualDecoder : NullDecoder<testEnumAltEnumDual>
{
  public string altEnumDual { get; set; } = default!;

  internal static testEnumAltEnumDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public static class test_alt_enum_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_alt_enum_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestAltEnumDualObject>(testAltEnumDualDecoder.Factory)
      .AddDecoder<testEnumAltEnumDual>(testEnumAltEnumDualDecoder.Factory);
}
