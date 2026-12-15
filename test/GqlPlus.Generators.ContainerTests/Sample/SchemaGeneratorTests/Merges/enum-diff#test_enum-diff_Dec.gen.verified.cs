//HintName: test_enum-diff_Dec.gen.cs
// Generated from {CurrentDirectory}enum-diff.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_enum_diff;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDiffDecoder : NullDecoder<testEnumDiff>
{
  public string one { get; set; } = default!;
  public string two { get; set; } = default!;

  internal static testEnumDiffDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_enum_diffDecoders
{
  public static IDecoderRepositoryBuilder Addtest_enum_diffDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumDiff>(testEnumDiffDecoder.Factory);
}
