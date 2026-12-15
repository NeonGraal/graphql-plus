//HintName: test_domain-enum-exclude-parent_Dec.gen.cs
// Generated from {CurrentDirectory}domain-enum-exclude-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_exclude_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumExclPrntDecoder : NullDecoder<ItestDmnEnumExclPrnt>
{

  internal static testDmnEnumExclPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDmnEnumExclPrntDecoder : NullDecoder<testEnumDmnEnumExclPrnt>
{
  public string prnt_dmnEnumExclPrnt { get; set; } = default!;
  public string dmnEnumExclPrntPrnt { get; set; } = default!;
  public string dmnEnumExclPrnt { get; set; } = default!;
  public string dmnEnumExclPrntValue { get; set; } = default!;

  internal static testEnumDmnEnumExclPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDmnEnumExclPrntDecoder : NullDecoder<testPrntDmnEnumExclPrnt>
{
  public string prnt_dmnEnumExclPrnt { get; set; } = default!;
  public string dmnEnumExclPrntPrnt { get; set; } = default!;

  internal static testPrntDmnEnumExclPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_exclude_parentDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_enum_exclude_parentDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnEnumExclPrnt>(testDmnEnumExclPrntDecoder.Factory)
      .AddDecoder<testEnumDmnEnumExclPrnt>(testEnumDmnEnumExclPrntDecoder.Factory)
      .AddDecoder<testPrntDmnEnumExclPrnt>(testPrntDmnEnumExclPrntDecoder.Factory);
}
