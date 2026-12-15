//HintName: test_enum-parent-dup_Enc.gen.cs
// Generated from {CurrentDirectory}enum-parent-dup.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_enum_parent_dup;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumPrntDupEncoder : IEncoder<testEnumPrntDup>
{
  public IGqlpValue Encode(testEnumPrntDup input)
    => input.EncodeEnum("EnumPrntDup");

  internal static testEnumPrntDupEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntEnumPrntDupEncoder : IEncoder<testPrntEnumPrntDup>
{
  public IGqlpValue Encode(testPrntEnumPrntDup input)
    => input.EncodeEnum("PrntEnumPrntDup");

  internal static testPrntEnumPrntDupEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_enum_parent_dupEncoders
{
  public static IEncoderRepositoryBuilder Addtest_enum_parent_dupEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<testEnumPrntDup>(testEnumPrntDupEncoder.Factory)
      .AddEncoder<testPrntEnumPrntDup>(testPrntEnumPrntDupEncoder.Factory);
}
