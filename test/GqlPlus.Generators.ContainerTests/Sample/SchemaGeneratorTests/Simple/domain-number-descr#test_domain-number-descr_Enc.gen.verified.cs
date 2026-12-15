//HintName: test_domain-number-descr_Enc.gen.cs
// Generated from {CurrentDirectory}domain-number-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_number_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnNmbrDescrEncoder : IEncoder<ItestDmnNmbrDescr>
{
  public IGqlpValue Encode(ItestDmnNmbrDescr input)
    => input.Value!.Encode();

  internal static testDmnNmbrDescrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_number_descrEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_number_descrEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnNmbrDescr>(testDmnNmbrDescrEncoder.Factory);
}
