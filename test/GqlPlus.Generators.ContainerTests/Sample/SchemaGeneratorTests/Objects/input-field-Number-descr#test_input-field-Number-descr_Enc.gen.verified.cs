//HintName: test_input-field-Number-descr_Enc.gen.cs
// Generated from {CurrentDirectory}input-field-Number-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_Number_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInpFieldNmbrDescrEncoder : IEncoder<ItestInpFieldNmbrDescrObject>
{
  public IGqlpValue Encode(ItestInpFieldNmbrDescrObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testInpFieldNmbrDescrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_input_field_Number_descrEncoders
{
  public static IEncoderRepositoryBuilder Addtest_input_field_Number_descrEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestInpFieldNmbrDescrObject>(testInpFieldNmbrDescrEncoder.Factory);
}
