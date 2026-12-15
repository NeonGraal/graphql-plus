//HintName: test_alt-mod-Boolean+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}alt-mod-Boolean+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_mod_Boolean_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltModBoolDualEncoder : IEncoder<ItestAltModBoolDualObject>
{
  public IGqlpValue Encode(ItestAltModBoolDualObject input)
    => new GqlpUnit();

  internal static testAltModBoolDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltAltModBoolDualEncoder : IEncoder<ItestAltAltModBoolDualObject>
{
  public IGqlpValue Encode(ItestAltAltModBoolDualObject input)
    => new GqlpUnit()
      .Add("alt", input.Alt.Encode());

  internal static testAltAltModBoolDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_mod_Boolean_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_mod_Boolean_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltModBoolDualObject>(testAltModBoolDualEncoder.Factory)
      .AddEncoder<ItestAltAltModBoolDualObject>(testAltAltModBoolDualEncoder.Factory);
}
