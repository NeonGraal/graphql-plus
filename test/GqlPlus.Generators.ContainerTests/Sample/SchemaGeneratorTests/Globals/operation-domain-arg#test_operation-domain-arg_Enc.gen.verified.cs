//HintName: test_operation-domain-arg_Enc.gen.cs
// Generated from {CurrentDirectory}operation-domain-arg.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_operation_domain_arg;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCatOprDmnArgEncoder : IEncoder<ItestCatOprDmnArgObject>
{
  public IGqlpValue Encode(ItestCatOprDmnArgObject input)
    => new GqlpUnit();

  internal static testCatOprDmnArgEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_operation_domain_argEncoders
{
  public static IEncoderRepositoryBuilder Addtest_operation_domain_argEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCatOprDmnArgObject>(testCatOprDmnArgEncoder.Factory);
}
