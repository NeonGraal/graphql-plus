//HintName: test_object-alias+Input_Enc.gen.cs
// Generated from {CurrentDirectory}object-alias+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alias_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAliasInpEncoder : IEncoder<ItestObjAliasInpObject>
{
  public IGqlpValue Encode(ItestObjAliasInpObject input)
    => new GqlpUnit();

  internal static testObjAliasInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_alias_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_object_alias_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestObjAliasInpObject>(testObjAliasInpEncoder.Factory);
}
