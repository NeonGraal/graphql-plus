//HintName: test_object-alias+Input_Dec.gen.cs
// Generated from {CurrentDirectory}object-alias+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alias_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAliasInpDecoder : NullDecoder<ItestObjAliasInpObject>
{

  internal static testObjAliasInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_alias_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_object_alias_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestObjAliasInpObject>(testObjAliasInpDecoder.Factory);
}
