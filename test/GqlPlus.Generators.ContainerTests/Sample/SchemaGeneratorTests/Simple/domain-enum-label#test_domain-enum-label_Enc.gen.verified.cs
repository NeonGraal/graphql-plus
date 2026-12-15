//HintName: test_domain-enum-label_Enc.gen.cs
// Generated from {CurrentDirectory}domain-enum-label.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_label;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumLabelEncoder : IEncoder<ItestDmnEnumLabel>
{
  public IGqlpValue Encode(ItestDmnEnumLabel input)
    => input.Value?.EncodeEnum("testEnumDmnEnumLabel")!;

  internal static testDmnEnumLabelEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDmnEnumLabelEncoder : IEncoder<testEnumDmnEnumLabel>
{
  public IGqlpValue Encode(testEnumDmnEnumLabel input)
    => input.EncodeEnum("EnumDmnEnumLabel");

  internal static testEnumDmnEnumLabelEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_labelEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_enum_labelEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnEnumLabel>(testDmnEnumLabelEncoder.Factory)
      .AddEncoder<testEnumDmnEnumLabel>(testEnumDmnEnumLabelEncoder.Factory);
}
