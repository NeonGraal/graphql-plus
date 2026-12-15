//HintName: test_parent-dual+Input_Enc.gen.cs
// Generated from {CurrentDirectory}parent-dual+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_dual_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDualInpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestPrntDualInpObject>
{
  private readonly Encoder<ItestRefPrntDualInpObject> _itestRefPrntDualInp = encoders.EncoderFor<ItestRefPrntDualInpObject>();
  public IGqlpValue Encode(ItestPrntDualInpObject input)
    => _itestRefPrntDualInp.Encode(input);

  internal static testPrntDualInpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefPrntDualInpEncoder : IEncoder<ItestRefPrntDualInpObject>
{
  public IGqlpValue Encode(ItestRefPrntDualInpObject input)
    => new GqlpUnit()
      .Add("parent", input.Parent.Encode());

  internal static testRefPrntDualInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_parent_dual_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_parent_dual_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestPrntDualInpObject>(testPrntDualInpEncoder.Factory)
      .AddEncoder<ItestRefPrntDualInpObject>(testRefPrntDualInpEncoder.Factory);
}
