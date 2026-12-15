//HintName: test_field-value-descr+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}field-value-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_value_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldValueDescrDualDecoder : NullDecoder<ItestFieldValueDescrDualObject>
{
  public testEnumFieldValueDescrDual Field { get; set; } = default!;

  internal static testFieldValueDescrDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldValueDescrDualDecoder : NullDecoder<testEnumFieldValueDescrDual>
{
  public string fieldValueDescrDual { get; set; } = default!;

  internal static testEnumFieldValueDescrDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_value_descr_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_value_descr_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldValueDescrDualObject>(testFieldValueDescrDualDecoder.Factory)
      .AddDecoder<testEnumFieldValueDescrDual>(testEnumFieldValueDescrDualDecoder.Factory);
}
