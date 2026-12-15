//HintName: test_field-dual+Input_Enc.gen.cs
// Generated from {CurrentDirectory}field-dual+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_dual_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldDualInpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestFieldDualInpObject>
{
  private readonly Encoder<ItestFldFieldDualInp> _itestFldFieldDualInp = encoders.EncoderFor<ItestFldFieldDualInp>();
  public IGqlpValue Encode(ItestFieldDualInpObject input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _itestFldFieldDualInp);

  internal static testFieldDualInpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldFieldDualInpEncoder : IEncoder<ItestFldFieldDualInpObject>
{
  public IGqlpValue Encode(ItestFldFieldDualInpObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testFldFieldDualInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_dual_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_dual_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldDualInpObject>(testFieldDualInpEncoder.Factory)
      .AddEncoder<ItestFldFieldDualInpObject>(testFldFieldDualInpEncoder.Factory);
}
