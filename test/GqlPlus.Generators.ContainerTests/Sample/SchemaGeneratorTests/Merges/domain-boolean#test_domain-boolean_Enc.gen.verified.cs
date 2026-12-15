//HintName: test_domain-boolean_Enc.gen.cs
// Generated from {CurrentDirectory}domain-boolean.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_boolean;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnBoolEncoder : IEncoder<ItestDmnBool>
{
  public IGqlpValue Encode(ItestDmnBool input)
    => input.Value!.Encode();

  internal static testDmnBoolEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_booleanEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_booleanEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnBool>(testDmnBoolEncoder.Factory);
}
