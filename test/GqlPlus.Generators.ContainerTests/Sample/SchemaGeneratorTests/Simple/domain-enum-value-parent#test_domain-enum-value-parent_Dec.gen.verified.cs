//HintName: test_domain-enum-value-parent_Dec.gen.cs
// Generated from {CurrentDirectory}domain-enum-value-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_value_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumValuePrntDecoder : NullDecoder<ItestDmnEnumValuePrnt>
{

  internal static testDmnEnumValuePrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDmnEnumValuePrntDecoder : NullDecoder<testEnumDmnEnumValuePrnt>
{
  public string prnt_dmnEnumValuePrnt { get; set; } = default!;
  public string dmnEnumValuePrnt { get; set; } = default!;

  internal static testEnumDmnEnumValuePrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDmnEnumValuePrntDecoder : NullDecoder<testPrntDmnEnumValuePrnt>
{
  public string prnt_dmnEnumValuePrnt { get; set; } = default!;

  internal static testPrntDmnEnumValuePrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_value_parentDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_enum_value_parentDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnEnumValuePrnt>(testDmnEnumValuePrntDecoder.Factory)
      .AddDecoder<testEnumDmnEnumValuePrnt>(testEnumDmnEnumValuePrntDecoder.Factory)
      .AddDecoder<testPrntDmnEnumValuePrnt>(testPrntDmnEnumValuePrntDecoder.Factory);
}
