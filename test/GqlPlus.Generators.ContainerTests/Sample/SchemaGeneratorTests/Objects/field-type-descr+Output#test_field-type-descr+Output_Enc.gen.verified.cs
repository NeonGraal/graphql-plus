//HintName: test_field-type-descr+Output_Enc.gen.cs
// Generated from {CurrentDirectory}field-type-descr+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_type_descr_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldTypeDescrOutpEncoder : IEncoder<ItestFieldTypeDescrOutpObject>
{
  public IGqlpValue Encode(ItestFieldTypeDescrOutpObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testFieldTypeDescrOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_type_descr_OutputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_type_descr_OutputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldTypeDescrOutpObject>(testFieldTypeDescrOutpEncoder.Factory);
}
