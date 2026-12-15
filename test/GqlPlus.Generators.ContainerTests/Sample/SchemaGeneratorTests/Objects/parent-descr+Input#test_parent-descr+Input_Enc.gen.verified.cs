//HintName: test_parent-descr+Input_Enc.gen.cs
// Generated from {CurrentDirectory}parent-descr+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDescrInpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestPrntDescrInpObject>
{
  private readonly Encoder<ItestRefPrntDescrInpObject> _itestRefPrntDescrInp = encoders.EncoderFor<ItestRefPrntDescrInpObject>();
  public IGqlpValue Encode(ItestPrntDescrInpObject input)
    => _itestRefPrntDescrInp.Encode(input);

  internal static testPrntDescrInpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefPrntDescrInpEncoder : IEncoder<ItestRefPrntDescrInpObject>
{
  public IGqlpValue Encode(ItestRefPrntDescrInpObject input)
    => new GqlpUnit()
      .Add("parent", input.Parent.Encode());

  internal static testRefPrntDescrInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_parent_descr_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_parent_descr_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestPrntDescrInpObject>(testPrntDescrInpEncoder.Factory)
      .AddEncoder<ItestRefPrntDescrInpObject>(testRefPrntDescrInpEncoder.Factory);
}
