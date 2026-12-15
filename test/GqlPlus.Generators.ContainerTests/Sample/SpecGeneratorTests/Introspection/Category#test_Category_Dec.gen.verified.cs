//HintName: test_Category_Dec.gen.cs
// Generated from {CurrentDirectory}Category.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Category;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ResolutionDecoder : NullDecoder<test_Resolution>
{
  public string Parallel { get; set; } = default!;
  public string Sequential { get; set; } = default!;
  public string Single { get; set; } = default!;

  internal static test_ResolutionDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_CategoryDecoders
{
  public static IDecoderRepositoryBuilder Addtest_CategoryDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<test_Resolution>(test_ResolutionDecoder.Factory);
}
