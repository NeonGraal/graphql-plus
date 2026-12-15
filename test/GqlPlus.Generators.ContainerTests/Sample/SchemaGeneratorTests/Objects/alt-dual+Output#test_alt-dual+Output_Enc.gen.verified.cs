//HintName: test_alt-dual+Output_Enc.gen.cs
// Generated from {CurrentDirectory}alt-dual+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_alt_dual_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltDualOutpEncoder : IEncoder<ItestAltDualOutpObject>
{
  public IGqlpValue Encode(ItestAltDualOutpObject input)
    => new GqlpUnit();

  internal static testAltDualOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjDualAltDualOutpEncoder : IEncoder<ItestObjDualAltDualOutpObject>
{
  public IGqlpValue Encode(ItestObjDualAltDualOutpObject input)
    => new GqlpUnit()
      .Add("alt", input.Alt.Encode());

  internal static testObjDualAltDualOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_alt_dual_OutputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_alt_dual_OutputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestAltDualOutpObject>(testAltDualOutpEncoder.Factory)
      .AddEncoder<ItestObjDualAltDualOutpObject>(testObjDualAltDualOutpEncoder.Factory);
}
