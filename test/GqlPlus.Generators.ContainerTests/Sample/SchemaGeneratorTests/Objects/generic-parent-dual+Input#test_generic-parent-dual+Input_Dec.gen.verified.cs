//HintName: test_generic-parent-dual+Input_Dec.gen.cs
// Generated from {CurrentDirectory}generic-parent-dual+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_dual_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcPrntDualInpDecoder : NullDecoder<ItestGnrcPrntDualInpObject>
{

  internal static testGnrcPrntDualInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefGnrcPrntDualInpDecoder<TRef>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltGnrcPrntDualInpDecoder : NullDecoder<ItestAltGnrcPrntDualInpObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltGnrcPrntDualInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_parent_dual_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_generic_parent_dual_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestGnrcPrntDualInpObject>(testGnrcPrntDualInpDecoder.Factory)
      .AddDecoder<ItestAltGnrcPrntDualInpObject>(testAltGnrcPrntDualInpDecoder.Factory);
}
