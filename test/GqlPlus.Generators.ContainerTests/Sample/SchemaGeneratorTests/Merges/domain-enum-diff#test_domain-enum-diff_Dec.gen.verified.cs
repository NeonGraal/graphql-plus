//HintName: test_domain-enum-diff_Dec.gen.cs
// Generated from {CurrentDirectory}domain-enum-diff.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_diff;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumDiffDecoder : NullDecoder<ItestDmnEnumDiff>
{

  internal static testDmnEnumDiffDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_diffDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_enum_diffDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnEnumDiff>(testDmnEnumDiffDecoder.Factory);
}
