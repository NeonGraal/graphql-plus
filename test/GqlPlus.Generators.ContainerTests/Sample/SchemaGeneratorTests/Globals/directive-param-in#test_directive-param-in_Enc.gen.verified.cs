//HintName: test_directive-param-in_Enc.gen.cs
// Generated from {CurrentDirectory}directive-param-in.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_directive_param_in;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInDrctParamInEncoder : IEncoder<ItestInDrctParamInObject>
{
  public IGqlpValue Encode(ItestInDrctParamInObject input)
    => new GqlpUnit();

  internal static testInDrctParamInEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_directive_param_inEncoders
{
  public static IEncoderRepositoryBuilder Addtest_directive_param_inEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestInDrctParamInObject>(testInDrctParamInEncoder.Factory);
}
