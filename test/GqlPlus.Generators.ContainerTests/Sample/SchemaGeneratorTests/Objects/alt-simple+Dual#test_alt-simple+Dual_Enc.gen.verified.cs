//HintName: test_alt-simple+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}alt-simple+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_simple_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltSmplDualEncoder : IEncoder<ItestAltSmplDualObject>
{
  public IGqlpValue Encode(ItestAltSmplDualObject input)
    => new GqlpUnit();

  internal static testAltSmplDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_simple_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_simple_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltSmplDualObject>(testAltSmplDualEncoder.Factory);
}
