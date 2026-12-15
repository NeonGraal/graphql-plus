//HintName: test_enum-diff_Enc.gen.cs
// Generated from {CurrentDirectory}enum-diff.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_enum_diff;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDiffEncoder : IEncoder<testEnumDiff>
{
  public IGqlpValue Encode(testEnumDiff input)
    => input.EncodeEnum("EnumDiff");

  internal static testEnumDiffEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_enum_diffEncoders
{
  public static IEncoderRepositoryBuilder Addtest_enum_diffEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<testEnumDiff>(testEnumDiffEncoder.Factory);
}
