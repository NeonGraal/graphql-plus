//HintName: test_field-value+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}field-value+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldValueDualDecoder : NullDecoder<ItestFieldValueDualObject>
{
  public testEnumFieldValueDual Field { get; set; } = default!;

  internal static testFieldValueDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldValueDualDecoder : NullDecoder<testEnumFieldValueDual>
{
  public string fieldValueDual { get; set; } = default!;

  internal static testEnumFieldValueDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_value_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_value_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldValueDualObject>(testFieldValueDualDecoder.Factory)
      .AddDecoder<testEnumFieldValueDual>(testEnumFieldValueDualDecoder.Factory);
}
