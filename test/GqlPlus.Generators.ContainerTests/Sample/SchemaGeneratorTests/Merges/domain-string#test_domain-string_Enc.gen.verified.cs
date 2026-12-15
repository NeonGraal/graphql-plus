//HintName: test_domain-string_Enc.gen.cs
// Generated from {CurrentDirectory}domain-string.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_string;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testDmnStrEncoder : IEncoder<ItestDmnStr>
{
  public IGqlpValue Encode(ItestDmnStr input)
    => input.Value!.Encode();

  internal static testDmnStrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public static class test_domain_stringEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_stringEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnStr>(testDmnStrEncoder.Factory);
}
