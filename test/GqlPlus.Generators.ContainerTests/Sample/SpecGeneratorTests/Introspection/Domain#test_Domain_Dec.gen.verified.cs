//HintName: test_Domain_Dec.gen.cs
// Generated from {CurrentDirectory}Domain.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Domain;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainKindDecoder : NullDecoder<test_DomainKind>
{
  public string Boolean { get; set; } = default!;
  public string Enum { get; set; } = default!;
  public string Number { get; set; } = default!;
  public string String { get; set; } = default!;

  internal static test_DomainKindDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_BaseDomainItemDecoder : NullDecoder<Itest_BaseDomainItemObject>
{
  public bool Exclude { get; set; } = default!;

  internal static test_BaseDomainItemDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainTrueFalseDecoder : NullDecoder<Itest_DomainTrueFalseObject>
{
  public bool Value { get; set; } = default!;

  internal static test_DomainTrueFalseDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainRangeDecoder : NullDecoder<Itest_DomainRangeObject>
{
  public decimal? Lower { get; set; } = default!;
  public decimal? Upper { get; set; } = default!;

  internal static test_DomainRangeDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainRegexDecoder : NullDecoder<Itest_DomainRegexObject>
{
  public string Pattern { get; set; } = default!;

  internal static test_DomainRegexDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_DomainDecoders
{
  public static IDecoderRepositoryBuilder Addtest_DomainDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<test_DomainKind>(test_DomainKindDecoder.Factory)
      .AddDecoder<Itest_BaseDomainItemObject>(test_BaseDomainItemDecoder.Factory)
      .AddDecoder<Itest_DomainTrueFalseObject>(test_DomainTrueFalseDecoder.Factory)
      .AddDecoder<Itest_DomainRangeObject>(test_DomainRangeDecoder.Factory)
      .AddDecoder<Itest_DomainRegexObject>(test_DomainRegexDecoder.Factory);
}
