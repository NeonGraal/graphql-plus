//HintName: test_input-field-Number_Enc.gen.cs
// Generated from {CurrentDirectory}input-field-Number.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_Number;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInpFieldNmbrEncoder : IEncoder<ItestInpFieldNmbrObject>
{
  public IGqlpValue Encode(ItestInpFieldNmbrObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testInpFieldNmbrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_input_field_NumberEncoders
{
  public static IEncoderRepositoryBuilder Addtest_input_field_NumberEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestInpFieldNmbrObject>(testInpFieldNmbrEncoder.Factory);
}
