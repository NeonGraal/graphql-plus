//HintName: test_domain-enum-exclude_Enc.gen.cs
// Generated from {CurrentDirectory}domain-enum-exclude.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_exclude;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumExclEncoder : IEncoder<ItestDmnEnumExcl>
{
  public IGqlpValue Encode(ItestDmnEnumExcl input)
    => input.Value?.EncodeEnum("testEnumDmnEnumExcl")!;

  internal static testDmnEnumExclEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDmnEnumExclEncoder : IEncoder<testEnumDmnEnumExcl>
{
  public IGqlpValue Encode(testEnumDmnEnumExcl input)
    => input.EncodeEnum("EnumDmnEnumExcl");

  internal static testEnumDmnEnumExclEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_excludeEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_enum_excludeEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnEnumExcl>(testDmnEnumExclEncoder.Factory)
      .AddEncoder<testEnumDmnEnumExcl>(testEnumDmnEnumExclEncoder.Factory);
}
