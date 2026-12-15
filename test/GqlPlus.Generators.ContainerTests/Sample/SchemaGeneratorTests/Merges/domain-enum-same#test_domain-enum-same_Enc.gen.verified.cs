//HintName: test_domain-enum-same_Enc.gen.cs
// Generated from {CurrentDirectory}domain-enum-same.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_same;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumSameEncoder : IEncoder<ItestDmnEnumSame>
{
  public IGqlpValue Encode(ItestDmnEnumSame input)
    => input.Value?.EncodeEnum("bool")!;

  internal static testDmnEnumSameEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_sameEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_enum_sameEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnEnumSame>(testDmnEnumSameEncoder.Factory);
}
