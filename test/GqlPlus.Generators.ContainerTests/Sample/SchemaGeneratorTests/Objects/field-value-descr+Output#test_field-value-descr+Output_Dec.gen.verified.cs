//HintName: test_field-value-descr+Output_Dec.gen.cs
// Generated from {CurrentDirectory}field-value-descr+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_descr_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldValueDescrOutpDecoder : NullDecoder<testEnumFieldValueDescrOutp>
{
  public string fieldValueDescrOutp { get; set; } = default!;

  internal static testEnumFieldValueDescrOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_value_descr_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_value_descr_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumFieldValueDescrOutp>(testEnumFieldValueDescrOutpDecoder.Factory);
}
