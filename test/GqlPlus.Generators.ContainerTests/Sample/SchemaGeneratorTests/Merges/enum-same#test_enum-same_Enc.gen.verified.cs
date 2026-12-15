//HintName: test_enum-same_Enc.gen.cs
// Generated from {CurrentDirectory}enum-same.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_enum_same;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumSameEncoder : IEncoder<testEnumSame>
{
  public IGqlpValue Encode(testEnumSame input)
    => input.EncodeEnum("EnumSame");

  internal static testEnumSameEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_enum_sameEncoders
{
  public static IEncoderRepositoryBuilder Addtest_enum_sameEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<testEnumSame>(testEnumSameEncoder.Factory);
}
