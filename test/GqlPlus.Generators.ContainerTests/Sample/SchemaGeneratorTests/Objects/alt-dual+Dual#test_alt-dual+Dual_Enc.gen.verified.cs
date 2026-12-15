//HintName: test_alt-dual+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}alt-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltDualDualEncoder : IEncoder<ItestAltDualDualObject>
{
  public IGqlpValue Encode(ItestAltDualDualObject input)
    => new GqlpUnit();

  internal static testAltDualDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjDualAltDualDualEncoder : IEncoder<ItestObjDualAltDualDualObject>
{
  public IGqlpValue Encode(ItestObjDualAltDualDualObject input)
    => new GqlpUnit()
      .Add("alt", input.Alt.Encode());

  internal static testObjDualAltDualDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_dual_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_dual_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltDualDualObject>(testAltDualDualEncoder.Factory)
      .AddEncoder<ItestObjDualAltDualDualObject>(testObjDualAltDualDualEncoder.Factory);
}
