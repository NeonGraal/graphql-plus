//HintName: test_domain-boolean-diff_Enc.gen.cs
// Generated from {CurrentDirectory}domain-boolean-diff.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_boolean_diff;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnBoolDiffEncoder : IEncoder<ItestDmnBoolDiff>
{
  public IGqlpValue Encode(ItestDmnBoolDiff input)
    => input.Value!.Encode();

  internal static testDmnBoolDiffEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_boolean_diffEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_boolean_diffEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnBoolDiff>(testDmnBoolDiffEncoder.Factory);
}
