//HintName: test_domain-enum-unique_Dec.gen.cs
// Generated from {CurrentDirectory}domain-enum-unique.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_unique;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testDmnEnumUnqDecoder : NullDecoder<ItestDmnEnumUnq>
{

  internal static testDmnEnumUnqDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testEnumDmnEnumUnqDecoder : NullDecoder<testEnumDmnEnumUnq>
{
  public string enum_dmnEnumUnq { get; set; } = default!;
  public string dmnEnumUnq { get; set; } = default!;
  public string dmnEnumUnqValue { get; set; } = default!;

  internal static testEnumDmnEnumUnqDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testDupDmnEnumUnqDecoder : NullDecoder<testDupDmnEnumUnq>
{
  public string dmnEnumUnq { get; set; } = default!;
  public string dup_dmnEnumUnq { get; set; } = default!;
  public string dmnEnumUnqDup { get; set; } = default!;

  internal static testDupDmnEnumUnqDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public static class test_domain_enum_uniqueDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_enum_uniqueDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnEnumUnq>(testDmnEnumUnqDecoder.Factory)
      .AddDecoder<testEnumDmnEnumUnq>(testEnumDmnEnumUnqDecoder.Factory)
      .AddDecoder<testDupDmnEnumUnq>(testDupDmnEnumUnqDecoder.Factory);
}
