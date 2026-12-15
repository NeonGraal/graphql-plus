//HintName: test_domain-enum-all-parent_Dec.gen.cs
// Generated from {CurrentDirectory}domain-enum-all-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_all_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumAllPrntDecoder : NullDecoder<ItestDmnEnumAllPrnt>
{

  internal static testDmnEnumAllPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDmnEnumAllPrntDecoder : NullDecoder<testEnumDmnEnumAllPrnt>
{
  public string prnt_dmnEnumAllPrnt { get; set; } = default!;
  public string dmnEnumAllPrntPrnt { get; set; } = default!;
  public string dmnEnumAllPrnt { get; set; } = default!;
  public string dmnEnumAllPrntValue { get; set; } = default!;

  internal static testEnumDmnEnumAllPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDmnEnumAllPrntDecoder : NullDecoder<testPrntDmnEnumAllPrnt>
{
  public string prnt_dmnEnumAllPrnt { get; set; } = default!;
  public string dmnEnumAllPrntPrnt { get; set; } = default!;

  internal static testPrntDmnEnumAllPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_all_parentDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_enum_all_parentDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnEnumAllPrnt>(testDmnEnumAllPrntDecoder.Factory)
      .AddDecoder<testEnumDmnEnumAllPrnt>(testEnumDmnEnumAllPrntDecoder.Factory)
      .AddDecoder<testPrntDmnEnumAllPrnt>(testPrntDmnEnumAllPrntDecoder.Factory);
}
