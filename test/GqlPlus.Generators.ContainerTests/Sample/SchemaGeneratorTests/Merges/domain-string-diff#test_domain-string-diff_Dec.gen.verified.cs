//HintName: test_domain-string-diff_Dec.gen.cs
// Generated from {CurrentDirectory}domain-string-diff.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_string_diff;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnStrDiffDecoder : NullDecoder<ItestDmnStrDiff>
{

  internal static testDmnStrDiffDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_string_diffDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_string_diffDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnStrDiff>(testDmnStrDiffDecoder.Factory);
}
