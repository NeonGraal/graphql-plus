//HintName: test_field-dual+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}field-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldDualDualDecoder : NullDecoder<ItestFieldDualDualObject>
{
  public ItestFldFieldDualDual Field { get; set; } = default!;

  internal static testFieldDualDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldFieldDualDualDecoder : NullDecoder<ItestFldFieldDualDualObject>
{
  public decimal Field { get; set; } = default!;

  internal static testFldFieldDualDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_dual_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_dual_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldDualDualObject>(testFieldDualDualDecoder.Factory)
      .AddDecoder<ItestFldFieldDualDualObject>(testFldFieldDualDualDecoder.Factory);
}
