//HintName: test_field-enum+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}field-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldEnumDualDecoder : NullDecoder<ItestFieldEnumDualObject>
{
  public testEnumFieldEnumDual Field { get; set; } = default!;

  internal static testFieldEnumDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldEnumDualDecoder : NullDecoder<testEnumFieldEnumDual>
{
  public string fieldEnumDual { get; set; } = default!;

  internal static testEnumFieldEnumDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_enum_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_enum_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldEnumDualObject>(testFieldEnumDualDecoder.Factory)
      .AddDecoder<testEnumFieldEnumDual>(testEnumFieldEnumDualDecoder.Factory);
}
