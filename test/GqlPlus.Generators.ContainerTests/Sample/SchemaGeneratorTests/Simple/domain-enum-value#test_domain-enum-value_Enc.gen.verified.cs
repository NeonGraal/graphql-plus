//HintName: test_domain-enum-value_Enc.gen.cs
// Generated from {CurrentDirectory}domain-enum-value.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_value;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumValueEncoder : IEncoder<ItestDmnEnumValue>
{
  public IGqlpValue Encode(ItestDmnEnumValue input)
    => input.Value?.EncodeEnum("testEnumDmnEnumValue")!;

  internal static testDmnEnumValueEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDmnEnumValueEncoder : IEncoder<testEnumDmnEnumValue>
{
  public IGqlpValue Encode(testEnumDmnEnumValue input)
    => input.EncodeEnum("EnumDmnEnumValue");

  internal static testEnumDmnEnumValueEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_valueEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_enum_valueEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnEnumValue>(testDmnEnumValueEncoder.Factory)
      .AddEncoder<testEnumDmnEnumValue>(testEnumDmnEnumValueEncoder.Factory);
}
