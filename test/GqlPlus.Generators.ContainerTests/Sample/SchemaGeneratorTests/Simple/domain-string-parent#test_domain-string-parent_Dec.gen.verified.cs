//HintName: test_domain-string-parent_Dec.gen.cs
// Generated from {CurrentDirectory}domain-string-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_string_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnStrPrntDecoder : NullDecoder<ItestDmnStrPrnt>
{

  internal static testDmnStrPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDmnStrPrntDecoder : NullDecoder<ItestPrntDmnStrPrnt>
{

  internal static testPrntDmnStrPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRegexDmnStrPrntDecoder : NullDecoder<ItestRegexDmnStrPrnt>
{

  internal static testRegexDmnStrPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_string_parentDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_string_parentDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnStrPrnt>(testDmnStrPrntDecoder.Factory)
      .AddDecoder<ItestPrntDmnStrPrnt>(testPrntDmnStrPrntDecoder.Factory)
      .AddDecoder<ItestRegexDmnStrPrnt>(testRegexDmnStrPrntDecoder.Factory);
}
