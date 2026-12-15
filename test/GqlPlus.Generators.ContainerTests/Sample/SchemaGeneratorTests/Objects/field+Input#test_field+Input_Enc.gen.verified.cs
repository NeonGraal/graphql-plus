//HintName: test_field+Input_Enc.gen.cs
// Generated from {CurrentDirectory}field+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldInpEncoder : IEncoder<ItestFieldInpObject>
{
  public IGqlpValue Encode(ItestFieldInpObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testFieldInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldInpObject>(testFieldInpEncoder.Factory);
}
