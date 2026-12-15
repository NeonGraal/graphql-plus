//HintName: test_domain-bool-descr_Enc.gen.cs
// Generated from {CurrentDirectory}domain-bool-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_bool_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnBoolDescrEncoder : IEncoder<ItestDmnBoolDescr>
{
  public IGqlpValue Encode(ItestDmnBoolDescr input)
    => input.Value!.Encode();

  internal static testDmnBoolDescrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_bool_descrEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_bool_descrEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnBoolDescr>(testDmnBoolDescrEncoder.Factory);
}
