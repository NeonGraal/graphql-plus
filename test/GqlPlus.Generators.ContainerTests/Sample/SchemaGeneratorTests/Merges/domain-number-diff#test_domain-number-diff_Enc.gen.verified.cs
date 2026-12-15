//HintName: test_domain-number-diff_Enc.gen.cs
// Generated from {CurrentDirectory}domain-number-diff.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_number_diff;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnNmbrDiffEncoder : IEncoder<ItestDmnNmbrDiff>
{
  public IGqlpValue Encode(ItestDmnNmbrDiff input)
    => input.Value!.Encode();

  internal static testDmnNmbrDiffEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_number_diffEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_number_diffEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnNmbrDiff>(testDmnNmbrDiffEncoder.Factory);
}
