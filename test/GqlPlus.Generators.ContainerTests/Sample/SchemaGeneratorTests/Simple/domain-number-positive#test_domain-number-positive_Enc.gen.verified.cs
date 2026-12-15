//HintName: test_domain-number-positive_Enc.gen.cs
// Generated from {CurrentDirectory}domain-number-positive.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_number_positive;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnNmbrPstvEncoder : IEncoder<ItestDmnNmbrPstv>
{
  public IGqlpValue Encode(ItestDmnNmbrPstv input)
    => input.Value!.Encode();

  internal static testDmnNmbrPstvEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_number_positiveEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_number_positiveEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnNmbrPstv>(testDmnNmbrPstvEncoder.Factory);
}
