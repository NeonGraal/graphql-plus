//HintName: test_domain-boolean-diff_Dec.gen.cs
// Generated from {CurrentDirectory}domain-boolean-diff.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_boolean_diff;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnBoolDiffDecoder : NullDecoder<ItestDmnBoolDiff>
{

  internal static testDmnBoolDiffDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_boolean_diffDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_boolean_diffDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnBoolDiff>(testDmnBoolDiffDecoder.Factory);
}
