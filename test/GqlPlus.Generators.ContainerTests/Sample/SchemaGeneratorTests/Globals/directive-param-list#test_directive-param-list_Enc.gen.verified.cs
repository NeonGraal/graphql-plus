//HintName: test_directive-param-list_Enc.gen.cs
// Generated from {CurrentDirectory}directive-param-list.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_directive_param_list;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInDrctParamListEncoder : IEncoder<ItestInDrctParamListObject>
{
  public IGqlpValue Encode(ItestInDrctParamListObject input)
    => new GqlpUnit();

  internal static testInDrctParamListEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_directive_param_listEncoders
{
  public static IEncoderRepositoryBuilder Addtest_directive_param_listEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestInDrctParamListObject>(testInDrctParamListEncoder.Factory);
}
