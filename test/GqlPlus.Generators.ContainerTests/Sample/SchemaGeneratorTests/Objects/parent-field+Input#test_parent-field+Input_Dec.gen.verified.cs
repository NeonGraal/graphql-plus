//HintName: test_parent-field+Input_Dec.gen.cs
// Generated from {CurrentDirectory}parent-field+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_field_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntFieldInpDecoder : NullDecoder<ItestPrntFieldInpObject>
{
  public decimal Field { get; set; } = default!;

  internal static testPrntFieldInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefPrntFieldInpDecoder : NullDecoder<ItestRefPrntFieldInpObject>
{
  public decimal Parent { get; set; } = default!;

  internal static testRefPrntFieldInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_parent_field_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_parent_field_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestPrntFieldInpObject>(testPrntFieldInpDecoder.Factory)
      .AddDecoder<ItestRefPrntFieldInpObject>(testRefPrntFieldInpDecoder.Factory);
}
