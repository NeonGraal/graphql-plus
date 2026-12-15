//HintName: test_domain-enum-all-descr_Dec.gen.cs
// Generated from {CurrentDirectory}domain-enum-all-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_all_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumAllDescrDecoder : NullDecoder<ItestDmnEnumAllDescr>
{

  internal static testDmnEnumAllDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDmnEnumAllDescrDecoder : NullDecoder<testEnumDmnEnumAllDescr>
{
  public string dmnEnumAllDescr { get; set; } = default!;
  public string enum_dmnEnumAllDescr { get; set; } = default!;
  public string dmnEnumAllDescrValue { get; set; } = default!;

  internal static testEnumDmnEnumAllDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_all_descrDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_enum_all_descrDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnEnumAllDescr>(testDmnEnumAllDescrDecoder.Factory)
      .AddDecoder<testEnumDmnEnumAllDescr>(testEnumDmnEnumAllDescrDecoder.Factory);
}
