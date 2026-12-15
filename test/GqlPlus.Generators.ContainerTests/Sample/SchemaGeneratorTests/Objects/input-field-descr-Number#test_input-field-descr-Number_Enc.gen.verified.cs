//HintName: test_input-field-descr-Number_Enc.gen.cs
// Generated from {CurrentDirectory}input-field-descr-Number.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_descr_Number;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInpFieldDescrNmbrEncoder : IEncoder<ItestInpFieldDescrNmbrObject>
{
  public IGqlpValue Encode(ItestInpFieldDescrNmbrObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testInpFieldDescrNmbrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_input_field_descr_NumberEncoders
{
  public static IEncoderRepositoryBuilder Addtest_input_field_descr_NumberEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestInpFieldDescrNmbrObject>(testInpFieldDescrNmbrEncoder.Factory);
}
