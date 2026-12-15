//HintName: test_domain-string-non-empty_Dec.gen.cs
// Generated from {CurrentDirectory}domain-string-non-empty.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_string_non_empty;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnStrNonEmptyDecoder : NullDecoder<ItestDmnStrNonEmpty>
{

  internal static testDmnStrNonEmptyDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRegexDmnStrNonEmptyDecoder : NullDecoder<ItestRegexDmnStrNonEmpty>
{

  internal static testRegexDmnStrNonEmptyDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_string_non_emptyDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_string_non_emptyDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnStrNonEmpty>(testDmnStrNonEmptyDecoder.Factory)
      .AddDecoder<ItestRegexDmnStrNonEmpty>(testRegexDmnStrNonEmptyDecoder.Factory);
}
