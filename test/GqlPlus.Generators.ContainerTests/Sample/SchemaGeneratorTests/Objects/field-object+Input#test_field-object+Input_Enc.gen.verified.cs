//HintName: test_field-object+Input_Enc.gen.cs
// Generated from {CurrentDirectory}field-object+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_object_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldObjInpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestFieldObjInpObject>
{
  private readonly Encoder<ItestFldFieldObjInp> _itestFldFieldObjInp = encoders.EncoderFor<ItestFldFieldObjInp>();
  public IGqlpValue Encode(ItestFieldObjInpObject input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _itestFldFieldObjInp);

  internal static testFieldObjInpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldFieldObjInpEncoder : IEncoder<ItestFldFieldObjInpObject>
{
  public IGqlpValue Encode(ItestFldFieldObjInpObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testFldFieldObjInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_object_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_object_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldObjInpObject>(testFieldObjInpEncoder.Factory)
      .AddEncoder<ItestFldFieldObjInpObject>(testFldFieldObjInpEncoder.Factory);
}
