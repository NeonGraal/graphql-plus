//HintName: test_domain-number-same_Dec.gen.cs
// Generated from {CurrentDirectory}domain-number-same.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_number_same;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnNmbrSameDecoder : NullDecoder<ItestDmnNmbrSame>
{

  internal static testDmnNmbrSameDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_number_sameDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_number_sameDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnNmbrSame>(testDmnNmbrSameDecoder.Factory);
}
