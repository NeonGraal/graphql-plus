//HintName: test_directive-param-opt_Enc.gen.cs
// Generated from {CurrentDirectory}directive-param-opt.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_directive_param_opt;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInDrctParamOptEncoder : IEncoder<ItestInDrctParamOptObject>
{
  public IGqlpValue Encode(ItestInDrctParamOptObject input)
    => new GqlpUnit();

  internal static testInDrctParamOptEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_directive_param_optEncoders
{
  public static IEncoderRepositoryBuilder Addtest_directive_param_optEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestInDrctParamOptObject>(testInDrctParamOptEncoder.Factory);
}
