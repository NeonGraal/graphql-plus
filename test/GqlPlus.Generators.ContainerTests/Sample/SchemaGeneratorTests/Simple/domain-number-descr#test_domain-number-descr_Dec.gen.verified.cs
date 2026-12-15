//HintName: test_domain-number-descr_Dec.gen.cs
// Generated from {CurrentDirectory}domain-number-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_number_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnNmbrDescrDecoder : NullDecoder<ItestDmnNmbrDescr>
{

  internal static testDmnNmbrDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_number_descrDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_number_descrDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnNmbrDescr>(testDmnNmbrDescrDecoder.Factory);
}
