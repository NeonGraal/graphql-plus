//HintName: test_domain-number-range_Enc.gen.cs
// Generated from {CurrentDirectory}domain-number-range.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_number_range;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnNmbrRangeEncoder : IEncoder<ItestDmnNmbrRange>
{
  public IGqlpValue Encode(ItestDmnNmbrRange input)
    => input.Value!.Encode();

  internal static testDmnNmbrRangeEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRegexDmnNmbrRangeEncoder : IEncoder<ItestRegexDmnNmbrRange>
{
  public IGqlpValue Encode(ItestRegexDmnNmbrRange input)
    => input.Value!.Encode();

  internal static testRegexDmnNmbrRangeEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_number_rangeEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_number_rangeEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnNmbrRange>(testDmnNmbrRangeEncoder.Factory)
      .AddEncoder<ItestRegexDmnNmbrRange>(testRegexDmnNmbrRangeEncoder.Factory);
}
