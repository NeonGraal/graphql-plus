//HintName: test_field-mod-Enum+Output_Dec.gen.cs
// Generated from {CurrentDirectory}field-mod-Enum+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_Enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldModEnumOutpDecoder : NullDecoder<testEnumFieldModEnumOutp>
{
  public string value { get; set; } = default!;

  internal static testEnumFieldModEnumOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_mod_Enum_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_mod_Enum_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumFieldModEnumOutp>(testEnumFieldModEnumOutpDecoder.Factory);
}
