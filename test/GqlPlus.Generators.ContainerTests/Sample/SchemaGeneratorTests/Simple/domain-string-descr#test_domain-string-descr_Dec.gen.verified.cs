//HintName: test_domain-string-descr_Dec.gen.cs
// Generated from {CurrentDirectory}domain-string-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_string_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnStrDescrDecoder : NullDecoder<ItestDmnStrDescr>
{

  internal static testDmnStrDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_string_descrDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_string_descrDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnStrDescr>(testDmnStrDescrDecoder.Factory);
}
