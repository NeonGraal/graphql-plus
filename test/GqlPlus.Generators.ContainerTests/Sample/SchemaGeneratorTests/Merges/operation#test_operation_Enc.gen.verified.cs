//HintName: test_operation_Enc.gen.cs
// Generated from {CurrentDirectory}operation.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_operation;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testOpEncoder : IEncoder<ItestOpObject>
{
  public IGqlpValue Encode(ItestOpObject input)
    => new GqlpUnit();

  internal static testOpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_operationEncoders
{
  public static IEncoderRepositoryBuilder Addtest_operationEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestOpObject>(testOpEncoder.Factory);
}
