//HintName: test_parent+Input_Enc.gen.cs
// Generated from {CurrentDirectory}parent+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntInpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestPrntInpObject>
{
  private readonly Encoder<ItestRefPrntInpObject> _itestRefPrntInp = encoders.EncoderFor<ItestRefPrntInpObject>();
  public IGqlpValue Encode(ItestPrntInpObject input)
    => _itestRefPrntInp.Encode(input);

  internal static testPrntInpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefPrntInpEncoder : IEncoder<ItestRefPrntInpObject>
{
  public IGqlpValue Encode(ItestRefPrntInpObject input)
    => new GqlpUnit()
      .Add("parent", input.Parent.Encode());

  internal static testRefPrntInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_parent_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_parent_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestPrntInpObject>(testPrntInpEncoder.Factory)
      .AddEncoder<ItestRefPrntInpObject>(testRefPrntInpEncoder.Factory);
}
