//HintName: test_generic-parent-dual+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}generic-parent-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcPrntDualDualDecoder : NullDecoder<ItestGnrcPrntDualDualObject>
{

  internal static testGnrcPrntDualDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefGnrcPrntDualDualDecoder<TRef>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltGnrcPrntDualDualDecoder : NullDecoder<ItestAltGnrcPrntDualDualObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltGnrcPrntDualDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_parent_dual_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_generic_parent_dual_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestGnrcPrntDualDualObject>(testGnrcPrntDualDualDecoder.Factory)
      .AddDecoder<ItestAltGnrcPrntDualDualObject>(testAltGnrcPrntDualDualDecoder.Factory);
}
