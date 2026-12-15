//HintName: test_field-type-descr+Input_Enc.gen.cs
// Generated from {CurrentDirectory}field-type-descr+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_type_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldTypeDescrInpEncoder : IEncoder<ItestFieldTypeDescrInpObject>
{
  public IGqlpValue Encode(ItestFieldTypeDescrInpObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testFieldTypeDescrInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_type_descr_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_type_descr_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldTypeDescrInpObject>(testFieldTypeDescrInpEncoder.Factory);
}
