//HintName: test_parent-descr+Input_Dec.gen.cs
// Generated from {CurrentDirectory}parent-descr+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDescrInpDecoder : NullDecoder<ItestPrntDescrInpObject>
{

  internal static testPrntDescrInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefPrntDescrInpDecoder : NullDecoder<ItestRefPrntDescrInpObject>
{
  public decimal Parent { get; set; } = default!;

  internal static testRefPrntDescrInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_parent_descr_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_parent_descr_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestPrntDescrInpObject>(testPrntDescrInpDecoder.Factory)
      .AddDecoder<ItestRefPrntDescrInpObject>(testRefPrntDescrInpDecoder.Factory);
}
