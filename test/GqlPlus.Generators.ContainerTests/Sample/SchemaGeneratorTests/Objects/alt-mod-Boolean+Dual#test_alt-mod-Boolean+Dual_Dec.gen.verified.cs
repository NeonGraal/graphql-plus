//HintName: test_alt-mod-Boolean+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}alt-mod-Boolean+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_mod_Boolean_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltModBoolDualDecoder : NullDecoder<ItestAltModBoolDualObject>
{

  internal static testAltModBoolDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltAltModBoolDualDecoder : NullDecoder<ItestAltAltModBoolDualObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltAltModBoolDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_mod_Boolean_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_alt_mod_Boolean_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestAltModBoolDualObject>(testAltModBoolDualDecoder.Factory)
      .AddDecoder<ItestAltAltModBoolDualObject>(testAltAltModBoolDualDecoder.Factory);
}
