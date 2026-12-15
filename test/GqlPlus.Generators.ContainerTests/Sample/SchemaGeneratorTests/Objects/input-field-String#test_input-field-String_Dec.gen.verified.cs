//HintName: test_input-field-String_Dec.gen.cs
// Generated from {CurrentDirectory}input-field-String.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_String;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInpFieldStrDecoder : NullDecoder<ItestInpFieldStrObject>
{
  public string Field { get; set; } = default!;

  internal static testInpFieldStrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_input_field_StringDecoders
{
  public static IDecoderRepositoryBuilder Addtest_input_field_StringDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestInpFieldStrObject>(testInpFieldStrDecoder.Factory);
}
