//HintName: test_domain-string-same_Enc.gen.cs
// Generated from {CurrentDirectory}domain-string-same.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_string_same;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnStrSameEncoder : IEncoder<ItestDmnStrSame>
{
  public IGqlpValue Encode(ItestDmnStrSame input)
    => input.Value!.Encode();

  internal static testDmnStrSameEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_string_sameEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_string_sameEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnStrSame>(testDmnStrSameEncoder.Factory);
}
