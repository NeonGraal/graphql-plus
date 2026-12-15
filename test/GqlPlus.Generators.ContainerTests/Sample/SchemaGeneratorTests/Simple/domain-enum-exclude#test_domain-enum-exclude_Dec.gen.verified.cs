//HintName: test_domain-enum-exclude_Dec.gen.cs
// Generated from {CurrentDirectory}domain-enum-exclude.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_exclude;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumExclDecoder : NullDecoder<ItestDmnEnumExcl>
{

  internal static testDmnEnumExclDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDmnEnumExclDecoder : NullDecoder<testEnumDmnEnumExcl>
{
  public string dmnEnumExcl { get; set; } = default!;
  public string enum_dmnEnumExcl { get; set; } = default!;
  public string dmnEnumExclValue { get; set; } = default!;

  internal static testEnumDmnEnumExclDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_excludeDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_enum_excludeDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnEnumExcl>(testDmnEnumExclDecoder.Factory)
      .AddDecoder<testEnumDmnEnumExcl>(testEnumDmnEnumExclDecoder.Factory);
}
