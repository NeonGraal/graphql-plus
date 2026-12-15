//HintName: test_field-mod-Enum+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}field-mod-Enum+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_Enum_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldModEnumDualDecoder : NullDecoder<ItestFieldModEnumDualObject>
{
  public IDictionary<testEnumFieldModEnumDual, string> Field { get; set; } = default!;

  internal static testFieldModEnumDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldModEnumDualDecoder : NullDecoder<testEnumFieldModEnumDual>
{
  public string value { get; set; } = default!;

  internal static testEnumFieldModEnumDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_mod_Enum_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_mod_Enum_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldModEnumDualObject>(testFieldModEnumDualDecoder.Factory)
      .AddDecoder<testEnumFieldModEnumDual>(testEnumFieldModEnumDualDecoder.Factory);
}
