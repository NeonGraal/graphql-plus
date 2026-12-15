//HintName: test_generic-alt-dual+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}generic-alt-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_alt_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcAltDualDualDecoder : NullDecoder<ItestGnrcAltDualDualObject>
{

  internal static testGnrcAltDualDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefGnrcAltDualDualDecoder<TRef>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltGnrcAltDualDualDecoder : NullDecoder<ItestAltGnrcAltDualDualObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltGnrcAltDualDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_alt_dual_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_generic_alt_dual_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestGnrcAltDualDualObject>(testGnrcAltDualDualDecoder.Factory)
      .AddDecoder<ItestAltGnrcAltDualDualObject>(testAltGnrcAltDualDualDecoder.Factory);
}
