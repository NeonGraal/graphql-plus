//HintName: test_object-parent+Input_Dec.gen.cs
// Generated from {CurrentDirectory}object-parent+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjPrntInpDecoder : NullDecoder<ItestObjPrntInpObject>
{

  internal static testObjPrntInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefObjPrntInpDecoder : NullDecoder<ItestRefObjPrntInpObject>
{

  internal static testRefObjPrntInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_parent_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_object_parent_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestObjPrntInpObject>(testObjPrntInpDecoder.Factory)
      .AddDecoder<ItestRefObjPrntInpObject>(testRefObjPrntInpDecoder.Factory);
}
