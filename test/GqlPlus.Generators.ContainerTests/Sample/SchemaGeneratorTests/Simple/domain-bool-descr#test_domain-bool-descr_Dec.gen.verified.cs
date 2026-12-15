//HintName: test_domain-bool-descr_Dec.gen.cs
// Generated from {CurrentDirectory}domain-bool-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_bool_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnBoolDescrDecoder : NullDecoder<ItestDmnBoolDescr>
{

  internal static testDmnBoolDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_bool_descrDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_bool_descrDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnBoolDescr>(testDmnBoolDescrDecoder.Factory);
}
