//HintName: test_alt+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}alt+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltDualEncoder : IEncoder<ItestAltDualObject>
{
  public IGqlpValue Encode(ItestAltDualObject input)
    => new GqlpUnit();

  internal static testAltDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltAltDualEncoder : IEncoder<ItestAltAltDualObject>
{
  public IGqlpValue Encode(ItestAltAltDualObject input)
    => new GqlpUnit()
      .Add("alt", input.Alt.Encode());

  internal static testAltAltDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltDualObject>(testAltDualEncoder.Factory)
      .AddEncoder<ItestAltAltDualObject>(testAltAltDualEncoder.Factory);
}
