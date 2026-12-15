//HintName: test_domain-number-diff_Dec.gen.cs
// Generated from {CurrentDirectory}domain-number-diff.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_number_diff;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnNmbrDiffDecoder : NullDecoder<ItestDmnNmbrDiff>
{

  internal static testDmnNmbrDiffDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_number_diffDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_number_diffDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnNmbrDiff>(testDmnNmbrDiffDecoder.Factory);
}
