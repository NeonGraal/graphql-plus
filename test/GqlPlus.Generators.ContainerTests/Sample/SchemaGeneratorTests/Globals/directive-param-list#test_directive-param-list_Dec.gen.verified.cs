//HintName: test_directive-param-list_Dec.gen.cs
// Generated from {CurrentDirectory}directive-param-list.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_directive_param_list;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInDrctParamListDecoder : NullDecoder<ItestInDrctParamListObject>
{

  internal static testInDrctParamListDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_directive_param_listDecoders
{
  public static IDecoderRepositoryBuilder Addtest_directive_param_listDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestInDrctParamListObject>(testInDrctParamListDecoder.Factory);
}
