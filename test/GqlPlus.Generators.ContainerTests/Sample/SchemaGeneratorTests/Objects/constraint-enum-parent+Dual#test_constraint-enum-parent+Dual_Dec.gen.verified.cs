//HintName: test_constraint-enum-parent+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-enum-parent+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_enum_parent_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCnstEnumPrntDualDecoder : NullDecoder<ItestCnstEnumPrntDualObject>
{

  internal static testCnstEnumPrntDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefCnstEnumPrntDualDecoder<TType>
{
  public TType Field { get; set; } = default!;
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumCnstEnumPrntDualDecoder : NullDecoder<testEnumCnstEnumPrntDual>
{
  public string parentCnstEnumPrntDual { get; set; } = default!;
  public string cnstEnumPrntDual { get; set; } = default!;

  internal static testEnumCnstEnumPrntDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testParentCnstEnumPrntDualDecoder : NullDecoder<testParentCnstEnumPrntDual>
{
  public string parentCnstEnumPrntDual { get; set; } = default!;

  internal static testParentCnstEnumPrntDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_enum_parent_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_enum_parent_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestCnstEnumPrntDualObject>(testCnstEnumPrntDualDecoder.Factory)
      .AddDecoder<testEnumCnstEnumPrntDual>(testEnumCnstEnumPrntDualDecoder.Factory)
      .AddDecoder<testParentCnstEnumPrntDual>(testParentCnstEnumPrntDualDecoder.Factory);
}
