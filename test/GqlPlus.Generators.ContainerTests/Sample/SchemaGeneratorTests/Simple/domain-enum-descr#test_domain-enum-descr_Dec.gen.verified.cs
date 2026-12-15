//HintName: test_domain-enum-descr_Dec.gen.cs
// Generated from {CurrentDirectory}domain-enum-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumDescrDecoder : NullDecoder<ItestDmnEnumDescr>
{

  internal static testDmnEnumDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDmnEnumDescrDecoder : NullDecoder<testEnumDmnEnumDescr>
{
  public string dmnEnumDescr { get; set; } = default!;

  internal static testEnumDmnEnumDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_descrDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_enum_descrDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnEnumDescr>(testDmnEnumDescrDecoder.Factory)
      .AddDecoder<testEnumDmnEnumDescr>(testEnumDmnEnumDescrDecoder.Factory);
}
