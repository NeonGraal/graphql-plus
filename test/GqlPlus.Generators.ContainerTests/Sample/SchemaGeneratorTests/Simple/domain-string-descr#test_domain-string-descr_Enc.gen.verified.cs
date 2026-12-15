//HintName: test_domain-string-descr_Enc.gen.cs
// Generated from {CurrentDirectory}domain-string-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_string_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnStrDescrEncoder : IEncoder<ItestDmnStrDescr>
{
  public IGqlpValue Encode(ItestDmnStrDescr input)
    => input.Value!.Encode();

  internal static testDmnStrDescrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_string_descrEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_string_descrEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnStrDescr>(testDmnStrDescrEncoder.Factory);
}
