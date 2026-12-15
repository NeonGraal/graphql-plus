//HintName: test_parent-alt+Input_Enc.gen.cs
// Generated from {CurrentDirectory}parent-alt+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_alt_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntAltInpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestPrntAltInpObject>
{
  private readonly Encoder<ItestRefPrntAltInpObject> _itestRefPrntAltInp = encoders.EncoderFor<ItestRefPrntAltInpObject>();
  public IGqlpValue Encode(ItestPrntAltInpObject input)
    => _itestRefPrntAltInp.Encode(input);

  internal static testPrntAltInpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefPrntAltInpEncoder : IEncoder<ItestRefPrntAltInpObject>
{
  public IGqlpValue Encode(ItestRefPrntAltInpObject input)
    => new GqlpUnit()
      .Add("parent", input.Parent.Encode());

  internal static testRefPrntAltInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_parent_alt_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_parent_alt_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestPrntAltInpObject>(testPrntAltInpEncoder.Factory)
      .AddEncoder<ItestRefPrntAltInpObject>(testRefPrntAltInpEncoder.Factory);
}
