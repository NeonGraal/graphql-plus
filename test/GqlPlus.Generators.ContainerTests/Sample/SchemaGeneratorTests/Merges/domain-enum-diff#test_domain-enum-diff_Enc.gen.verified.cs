//HintName: test_domain-enum-diff_Enc.gen.cs
// Generated from {CurrentDirectory}domain-enum-diff.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_diff;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumDiffEncoder : IEncoder<ItestDmnEnumDiff>
{
  public IGqlpValue Encode(ItestDmnEnumDiff input)
    => input.Value?.EncodeEnum("bool")!;

  internal static testDmnEnumDiffEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_diffEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_enum_diffEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnEnumDiff>(testDmnEnumDiffEncoder.Factory);
}
