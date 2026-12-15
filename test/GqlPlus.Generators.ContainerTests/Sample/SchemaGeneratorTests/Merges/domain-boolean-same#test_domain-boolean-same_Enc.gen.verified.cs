//HintName: test_domain-boolean-same_Enc.gen.cs
// Generated from {CurrentDirectory}domain-boolean-same.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_boolean_same;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnBoolSameEncoder : IEncoder<ItestDmnBoolSame>
{
  public IGqlpValue Encode(ItestDmnBoolSame input)
    => input.Value!.Encode();

  internal static testDmnBoolSameEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_boolean_sameEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_boolean_sameEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnBoolSame>(testDmnBoolSameEncoder.Factory);
}
