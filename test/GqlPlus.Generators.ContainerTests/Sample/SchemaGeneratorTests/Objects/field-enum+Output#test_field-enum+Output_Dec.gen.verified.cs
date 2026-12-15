//HintName: test_field-enum+Output_Dec.gen.cs
// Generated from {CurrentDirectory}field-enum+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldEnumOutpDecoder : NullDecoder<testEnumFieldEnumOutp>
{
  public string fieldEnumOutp { get; set; } = default!;

  internal static testEnumFieldEnumOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_enum_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_enum_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumFieldEnumOutp>(testEnumFieldEnumOutpDecoder.Factory);
}
