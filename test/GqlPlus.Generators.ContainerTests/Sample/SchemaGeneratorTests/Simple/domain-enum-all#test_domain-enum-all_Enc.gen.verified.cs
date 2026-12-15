//HintName: test_domain-enum-all_Enc.gen.cs
// Generated from {CurrentDirectory}domain-enum-all.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_all;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumAllEncoder : IEncoder<ItestDmnEnumAll>
{
  public IGqlpValue Encode(ItestDmnEnumAll input)
    => input.Value?.EncodeEnum("testEnumDmnEnumAll")!;

  internal static testDmnEnumAllEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDmnEnumAllEncoder : IEncoder<testEnumDmnEnumAll>
{
  public IGqlpValue Encode(testEnumDmnEnumAll input)
    => input.EncodeEnum("EnumDmnEnumAll");

  internal static testEnumDmnEnumAllEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_allEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_enum_allEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnEnumAll>(testDmnEnumAllEncoder.Factory)
      .AddEncoder<testEnumDmnEnumAll>(testEnumDmnEnumAllEncoder.Factory);
}
