//HintName: test_directive-param-dict_Enc.gen.cs
// Generated from {CurrentDirectory}directive-param-dict.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_directive_param_dict;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInDrctParamDictEncoder : IEncoder<ItestInDrctParamDictObject>
{
  public IGqlpValue Encode(ItestInDrctParamDictObject input)
    => new GqlpUnit();

  internal static testInDrctParamDictEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_directive_param_dictEncoders
{
  public static IEncoderRepositoryBuilder Addtest_directive_param_dictEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestInDrctParamDictObject>(testInDrctParamDictEncoder.Factory);
}
