//HintName: test_domain-string-same_Dec.gen.cs
// Generated from {CurrentDirectory}domain-string-same.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_string_same;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnStrSameDecoder : NullDecoder<ItestDmnStrSame>
{

  internal static testDmnStrSameDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_string_sameDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_string_sameDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnStrSame>(testDmnStrSameDecoder.Factory);
}
