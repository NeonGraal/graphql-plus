//HintName: test_enum-parent_Enc.gen.cs
// Generated from {CurrentDirectory}enum-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_enum_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumPrntEncoder : IEncoder<testEnumPrnt>
{
  public IGqlpValue Encode(testEnumPrnt input)
    => input.EncodeEnum("EnumPrnt");

  internal static testEnumPrntEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntEnumPrntEncoder : IEncoder<testPrntEnumPrnt>
{
  public IGqlpValue Encode(testPrntEnumPrnt input)
    => input.EncodeEnum("PrntEnumPrnt");

  internal static testPrntEnumPrntEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_enum_parentEncoders
{
  public static IEncoderRepositoryBuilder Addtest_enum_parentEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<testEnumPrnt>(testEnumPrntEncoder.Factory)
      .AddEncoder<testPrntEnumPrnt>(testPrntEnumPrntEncoder.Factory);
}
