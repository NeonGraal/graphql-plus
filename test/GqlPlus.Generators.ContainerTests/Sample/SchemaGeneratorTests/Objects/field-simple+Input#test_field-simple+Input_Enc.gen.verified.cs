//HintName: test_field-simple+Input_Enc.gen.cs
// Generated from {CurrentDirectory}field-simple+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_simple_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldSmplInpEncoder : IEncoder<ItestFieldSmplInpObject>
{
  public IGqlpValue Encode(ItestFieldSmplInpObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testFieldSmplInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_simple_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_simple_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldSmplInpObject>(testFieldSmplInpEncoder.Factory);
}
