//HintName: test_domain-number-same_Enc.gen.cs
// Generated from {CurrentDirectory}domain-number-same.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_number_same;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnNmbrSameEncoder : IEncoder<ItestDmnNmbrSame>
{
  public IGqlpValue Encode(ItestDmnNmbrSame input)
    => input.Value!.Encode();

  internal static testDmnNmbrSameEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_number_sameEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_number_sameEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnNmbrSame>(testDmnNmbrSameEncoder.Factory);
}
