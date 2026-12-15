//HintName: test_domain-string_Dec.gen.cs
// Generated from {CurrentDirectory}domain-string.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_string;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnStrDecoder : NullDecoder<ItestDmnStr>
{

  internal static testDmnStrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_stringDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_stringDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnStr>(testDmnStrDecoder.Factory);
}
