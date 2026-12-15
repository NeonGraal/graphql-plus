//HintName: test_alt-mod-param+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}alt-mod-param+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_mod_param_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltModParamDualEncoder<TMod> : IEncoder<ItestAltModParamDualObject<TMod>>
{
  public IGqlpValue Encode(ItestAltModParamDualObject<TMod> input)
    => new GqlpUnit();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltAltModParamDualEncoder : IEncoder<ItestAltAltModParamDualObject>
{
  public IGqlpValue Encode(ItestAltAltModParamDualObject input)
    => new GqlpUnit()
      .Add("alt", input.Alt.Encode());

  internal static testAltAltModParamDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_mod_param_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_mod_param_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltAltModParamDualObject>(testAltAltModParamDualEncoder.Factory);
}
