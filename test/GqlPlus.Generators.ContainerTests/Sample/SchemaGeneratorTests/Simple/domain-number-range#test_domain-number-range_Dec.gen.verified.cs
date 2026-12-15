//HintName: test_domain-number-range_Dec.gen.cs
// Generated from {CurrentDirectory}domain-number-range.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_number_range;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testDmnNmbrRangeDecoder : NullDecoder<ItestDmnNmbrRange>
{

  internal static testDmnNmbrRangeDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testRegexDmnNmbrRangeDecoder : NullDecoder<ItestRegexDmnNmbrRange>
{

  internal static testRegexDmnNmbrRangeDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public static class test_domain_number_rangeDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_number_rangeDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnNmbrRange>(testDmnNmbrRangeDecoder.Factory)
      .AddDecoder<ItestRegexDmnNmbrRange>(testRegexDmnNmbrRangeDecoder.Factory);
}
