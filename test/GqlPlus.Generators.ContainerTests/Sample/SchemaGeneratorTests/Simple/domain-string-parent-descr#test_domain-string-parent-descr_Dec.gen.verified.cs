//HintName: test_domain-string-parent-descr_Dec.gen.cs
// Generated from {CurrentDirectory}domain-string-parent-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_string_parent_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnStrPrntDescrDecoder : NullDecoder<ItestDmnStrPrntDescr>
{

  internal static testDmnStrPrntDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDmnStrPrntDescrDecoder : NullDecoder<ItestPrntDmnStrPrntDescr>
{

  internal static testPrntDmnStrPrntDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_string_parent_descrDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_string_parent_descrDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnStrPrntDescr>(testDmnStrPrntDescrDecoder.Factory)
      .AddDecoder<ItestPrntDmnStrPrntDescr>(testPrntDmnStrPrntDescrDecoder.Factory);
}
