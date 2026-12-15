//HintName: test_field-value+Output_Dec.gen.cs
// Generated from {CurrentDirectory}field-value+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldValueOutpDecoder : NullDecoder<testEnumFieldValueOutp>
{
  public string fieldValueOutp { get; set; } = default!;

  internal static testEnumFieldValueOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_value_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_value_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumFieldValueOutp>(testEnumFieldValueOutpDecoder.Factory);
}
