//HintName: test_input-field-descr-Number_Dec.gen.cs
// Generated from {CurrentDirectory}input-field-descr-Number.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_descr_Number;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInpFieldDescrNmbrDecoder : NullDecoder<ItestInpFieldDescrNmbrObject>
{
  public decimal Field { get; set; } = default!;

  internal static testInpFieldDescrNmbrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_input_field_descr_NumberDecoders
{
  public static IDecoderRepositoryBuilder Addtest_input_field_descr_NumberDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestInpFieldDescrNmbrObject>(testInpFieldDescrNmbrDecoder.Factory);
}
