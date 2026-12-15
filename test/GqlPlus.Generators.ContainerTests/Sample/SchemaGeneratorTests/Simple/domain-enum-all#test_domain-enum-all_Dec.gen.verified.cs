//HintName: test_domain-enum-all_Dec.gen.cs
// Generated from {CurrentDirectory}domain-enum-all.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_all;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumAllDecoder : NullDecoder<ItestDmnEnumAll>
{

  internal static testDmnEnumAllDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDmnEnumAllDecoder : NullDecoder<testEnumDmnEnumAll>
{
  public string dmnEnumAll { get; set; } = default!;
  public string enum_dmnEnumAll { get; set; } = default!;
  public string dmnEnumAllValue { get; set; } = default!;

  internal static testEnumDmnEnumAllDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_allDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_enum_allDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnEnumAll>(testDmnEnumAllDecoder.Factory)
      .AddDecoder<testEnumDmnEnumAll>(testEnumDmnEnumAllDecoder.Factory);
}
