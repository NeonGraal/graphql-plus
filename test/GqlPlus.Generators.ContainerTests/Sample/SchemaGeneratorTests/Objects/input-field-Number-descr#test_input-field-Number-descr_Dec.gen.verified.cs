//HintName: test_input-field-Number-descr_Dec.gen.cs
// Generated from {CurrentDirectory}input-field-Number-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_Number_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInpFieldNmbrDescrDecoder : NullDecoder<ItestInpFieldNmbrDescrObject>
{
  public decimal Field { get; set; } = default!;

  internal static testInpFieldNmbrDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_input_field_Number_descrDecoders
{
  public static IDecoderRepositoryBuilder Addtest_input_field_Number_descrDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestInpFieldNmbrDescrObject>(testInpFieldNmbrDescrDecoder.Factory);
}
