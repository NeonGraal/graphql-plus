//HintName: test_directive-param-in_Dec.gen.cs
// Generated from {CurrentDirectory}directive-param-in.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_directive_param_in;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInDrctParamInDecoder : NullDecoder<ItestInDrctParamInObject>
{

  internal static testInDrctParamInDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_directive_param_inDecoders
{
  public static IDecoderRepositoryBuilder Addtest_directive_param_inDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestInDrctParamInObject>(testInDrctParamInDecoder.Factory);
}
