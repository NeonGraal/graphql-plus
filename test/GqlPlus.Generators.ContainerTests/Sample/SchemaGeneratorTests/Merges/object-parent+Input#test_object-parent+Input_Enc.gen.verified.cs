//HintName: test_object-parent+Input_Enc.gen.cs
// Generated from {CurrentDirectory}object-parent+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjPrntInpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestObjPrntInpObject>
{
  private readonly Encoder<ItestRefObjPrntInpObject> _itestRefObjPrntInp = encoders.EncoderFor<ItestRefObjPrntInpObject>();
  public IGqlpValue Encode(ItestObjPrntInpObject input)
    => _itestRefObjPrntInp.Encode(input);

  internal static testObjPrntInpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefObjPrntInpEncoder : IEncoder<ItestRefObjPrntInpObject>
{
  public IGqlpValue Encode(ItestRefObjPrntInpObject input)
    => new GqlpUnit();

  internal static testRefObjPrntInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_parent_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_object_parent_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestObjPrntInpObject>(testObjPrntInpEncoder.Factory)
      .AddEncoder<ItestRefObjPrntInpObject>(testRefObjPrntInpEncoder.Factory);
}
