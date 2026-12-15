//HintName: test_alt-mod-param+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}alt-mod-param+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_mod_param_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltModParamDualDecoder<TMod>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltAltModParamDualDecoder : NullDecoder<ItestAltAltModParamDualObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltAltModParamDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_mod_param_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_alt_mod_param_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestAltAltModParamDualObject>(testAltAltModParamDualDecoder.Factory);
}
