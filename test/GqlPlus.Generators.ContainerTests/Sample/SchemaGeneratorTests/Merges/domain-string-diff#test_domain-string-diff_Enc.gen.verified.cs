//HintName: test_domain-string-diff_Enc.gen.cs
// Generated from {CurrentDirectory}domain-string-diff.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_string_diff;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnStrDiffEncoder : IEncoder<ItestDmnStrDiff>
{
  public IGqlpValue Encode(ItestDmnStrDiff input)
    => input.Value!.Encode();

  internal static testDmnStrDiffEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_string_diffEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_string_diffEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnStrDiff>(testDmnStrDiffEncoder.Factory);
}
