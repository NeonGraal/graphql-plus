//HintName: test_field-enum-parent+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}field-enum-parent+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_parent_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldEnumPrntDualDecoder : NullDecoder<ItestFieldEnumPrntDualObject>
{
  public testEnumFieldEnumPrntDual Field { get; set; } = default!;

  internal static testFieldEnumPrntDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldEnumPrntDualDecoder : NullDecoder<testEnumFieldEnumPrntDual>
{
  public string prnt_fieldEnumPrntDual { get; set; } = default!;
  public string fieldEnumPrntDual { get; set; } = default!;

  internal static testEnumFieldEnumPrntDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntFieldEnumPrntDualDecoder : NullDecoder<testPrntFieldEnumPrntDual>
{
  public string prnt_fieldEnumPrntDual { get; set; } = default!;

  internal static testPrntFieldEnumPrntDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_enum_parent_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_enum_parent_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldEnumPrntDualObject>(testFieldEnumPrntDualDecoder.Factory)
      .AddDecoder<testEnumFieldEnumPrntDual>(testEnumFieldEnumPrntDualDecoder.Factory)
      .AddDecoder<testPrntFieldEnumPrntDual>(testPrntFieldEnumPrntDualDecoder.Factory);
}
