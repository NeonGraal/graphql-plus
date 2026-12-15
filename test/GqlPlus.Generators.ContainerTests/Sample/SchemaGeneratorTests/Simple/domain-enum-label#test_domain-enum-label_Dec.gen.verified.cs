//HintName: test_domain-enum-label_Dec.gen.cs
// Generated from {CurrentDirectory}domain-enum-label.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_label;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumLabelDecoder : NullDecoder<ItestDmnEnumLabel>
{

  internal static testDmnEnumLabelDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDmnEnumLabelDecoder : NullDecoder<testEnumDmnEnumLabel>
{
  public string dmnEnumLabel { get; set; } = default!;

  internal static testEnumDmnEnumLabelDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_labelDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_enum_labelDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnEnumLabel>(testDmnEnumLabelDecoder.Factory)
      .AddDecoder<testEnumDmnEnumLabel>(testEnumDmnEnumLabelDecoder.Factory);
}
