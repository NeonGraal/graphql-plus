//HintName: test_operation-domain_Enc.gen.cs
// Generated from {CurrentDirectory}operation-domain.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_operation_domain;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCatOprDmnEncoder : IEncoder<ItestCatOprDmnObject>
{
  public IGqlpValue Encode(ItestCatOprDmnObject input)
    => new GqlpUnit();

  internal static testCatOprDmnEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_operation_domainEncoders
{
  public static IEncoderRepositoryBuilder Addtest_operation_domainEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCatOprDmnObject>(testCatOprDmnEncoder.Factory);
}
