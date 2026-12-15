//HintName: test_domain-enum-value_Dec.gen.cs
// Generated from {CurrentDirectory}domain-enum-value.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_value;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumValueDecoder : NullDecoder<ItestDmnEnumValue>
{

  internal static testDmnEnumValueDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDmnEnumValueDecoder : NullDecoder<testEnumDmnEnumValue>
{
  public string dmnEnumValue { get; set; } = default!;

  internal static testEnumDmnEnumValueDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_valueDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_enum_valueDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnEnumValue>(testDmnEnumValueDecoder.Factory)
      .AddDecoder<testEnumDmnEnumValue>(testEnumDmnEnumValueDecoder.Factory);
}
