//HintName: test_input-field-Number_Dec.gen.cs
// Generated from {CurrentDirectory}input-field-Number.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_Number;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInpFieldNmbrDecoder : NullDecoder<ItestInpFieldNmbrObject>
{
  public decimal Field { get; set; } = default!;

  internal static testInpFieldNmbrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_input_field_NumberDecoders
{
  public static IDecoderRepositoryBuilder Addtest_input_field_NumberDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestInpFieldNmbrObject>(testInpFieldNmbrDecoder.Factory);
}
