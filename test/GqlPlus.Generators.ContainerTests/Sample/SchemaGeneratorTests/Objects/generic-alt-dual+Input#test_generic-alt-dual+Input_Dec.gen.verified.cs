//HintName: test_generic-alt-dual+Input_Dec.gen.cs
// Generated from {CurrentDirectory}generic-alt-dual+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_dual_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcAltDualInpDecoder : NullDecoder<ItestGnrcAltDualInpObject>
{

  internal static testGnrcAltDualInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefGnrcAltDualInpDecoder<TRef>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltGnrcAltDualInpDecoder : NullDecoder<ItestAltGnrcAltDualInpObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltGnrcAltDualInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_alt_dual_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_generic_alt_dual_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestGnrcAltDualInpObject>(testGnrcAltDualInpDecoder.Factory)
      .AddDecoder<ItestAltGnrcAltDualInpObject>(testAltGnrcAltDualInpDecoder.Factory);
}
