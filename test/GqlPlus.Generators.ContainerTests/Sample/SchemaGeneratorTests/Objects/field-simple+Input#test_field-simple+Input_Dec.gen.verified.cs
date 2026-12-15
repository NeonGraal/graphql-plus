//HintName: test_field-simple+Input_Dec.gen.cs
// Generated from {CurrentDirectory}field-simple+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_simple_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldSmplInpDecoder : NullDecoder<ItestFieldSmplInpObject>
{
  public decimal Field { get; set; } = default!;

  internal static testFieldSmplInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_simple_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_simple_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldSmplInpObject>(testFieldSmplInpDecoder.Factory);
}
