//HintName: test_field-descr+Input_Enc.gen.cs
// Generated from {CurrentDirectory}field-descr+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldDescrInpEncoder : IEncoder<ItestFieldDescrInpObject>
{
  public IGqlpValue Encode(ItestFieldDescrInpObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testFieldDescrInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_descr_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_descr_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldDescrInpObject>(testFieldDescrInpEncoder.Factory);
}
