//HintName: test_field-dual+Input_Dec.gen.cs
// Generated from {CurrentDirectory}field-dual+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_dual_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldDualInpDecoder : NullDecoder<ItestFieldDualInpObject>
{
  public ItestFldFieldDualInp Field { get; set; } = default!;

  internal static testFieldDualInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldFieldDualInpDecoder : NullDecoder<ItestFldFieldDualInpObject>
{
  public decimal Field { get; set; } = default!;

  internal static testFldFieldDualInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_dual_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_dual_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldDualInpObject>(testFieldDualInpDecoder.Factory)
      .AddDecoder<ItestFldFieldDualInpObject>(testFldFieldDualInpDecoder.Factory);
}
