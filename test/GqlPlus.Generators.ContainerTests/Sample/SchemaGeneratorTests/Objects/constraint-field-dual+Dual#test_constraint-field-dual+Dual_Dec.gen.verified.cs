//HintName: test_constraint-field-dual+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-field-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_field_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCnstFieldDualDualDecoder : NullDecoder<ItestCnstFieldDualDualObject>
{

  internal static testCnstFieldDualDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefCnstFieldDualDualDecoder<TRef>
{
  public TRef Field { get; set; } = default!;
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntCnstFieldDualDualDecoder : NullDecoder<ItestPrntCnstFieldDualDualObject>
{

  internal static testPrntCnstFieldDualDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltCnstFieldDualDualDecoder : NullDecoder<ItestAltCnstFieldDualDualObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltCnstFieldDualDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_field_dual_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_field_dual_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestCnstFieldDualDualObject>(testCnstFieldDualDualDecoder.Factory)
      .AddDecoder<ItestPrntCnstFieldDualDualObject>(testPrntCnstFieldDualDualDecoder.Factory)
      .AddDecoder<ItestAltCnstFieldDualDualObject>(testAltCnstFieldDualDualDecoder.Factory);
}
