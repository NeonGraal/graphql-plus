//HintName: test_directive-param-dict_Dec.gen.cs
// Generated from {CurrentDirectory}directive-param-dict.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_directive_param_dict;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInDrctParamDictDecoder : NullDecoder<ItestInDrctParamDictObject>
{

  internal static testInDrctParamDictDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_directive_param_dictDecoders
{
  public static IDecoderRepositoryBuilder Addtest_directive_param_dictDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestInDrctParamDictObject>(testInDrctParamDictDecoder.Factory);
}
