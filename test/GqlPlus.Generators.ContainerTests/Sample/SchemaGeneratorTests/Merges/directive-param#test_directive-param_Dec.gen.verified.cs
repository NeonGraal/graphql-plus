//HintName: test_directive-param_Dec.gen.cs
// Generated from {CurrentDirectory}directive-param.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_directive_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInDrctParamDecoder : NullDecoder<ItestInDrctParamObject>
{

  internal static testInDrctParamDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_directive_paramDecoders
{
  public static IDecoderRepositoryBuilder Addtest_directive_paramDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestInDrctParamObject>(testInDrctParamDecoder.Factory);
}
