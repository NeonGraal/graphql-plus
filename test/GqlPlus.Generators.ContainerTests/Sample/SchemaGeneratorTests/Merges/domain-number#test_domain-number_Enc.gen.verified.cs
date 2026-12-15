//HintName: test_domain-number_Enc.gen.cs
// Generated from {CurrentDirectory}domain-number.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_number;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnNmbrEncoder : IEncoder<ItestDmnNmbr>
{
  public IGqlpValue Encode(ItestDmnNmbr input)
    => input.Value!.Encode();

  internal static testDmnNmbrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_numberEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_numberEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnNmbr>(testDmnNmbrEncoder.Factory);
}
