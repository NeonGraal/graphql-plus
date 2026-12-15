//HintName: test_directive-param_Enc.gen.cs
// Generated from {CurrentDirectory}directive-param.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_directive_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInDrctParamEncoder : IEncoder<ItestInDrctParamObject>
{
  public IGqlpValue Encode(ItestInDrctParamObject input)
    => new GqlpUnit();

  internal static testInDrctParamEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_directive_paramEncoders
{
  public static IEncoderRepositoryBuilder Addtest_directive_paramEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestInDrctParamObject>(testInDrctParamEncoder.Factory);
}
