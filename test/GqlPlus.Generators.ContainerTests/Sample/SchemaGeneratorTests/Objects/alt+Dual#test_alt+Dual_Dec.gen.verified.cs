//HintName: test_alt+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}alt+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltDualDecoder : NullDecoder<ItestAltDualObject>
{

  internal static testAltDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltAltDualDecoder : NullDecoder<ItestAltAltDualObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltAltDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_alt_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestAltDualObject>(testAltDualDecoder.Factory)
      .AddDecoder<ItestAltAltDualObject>(testAltAltDualDecoder.Factory);
}
