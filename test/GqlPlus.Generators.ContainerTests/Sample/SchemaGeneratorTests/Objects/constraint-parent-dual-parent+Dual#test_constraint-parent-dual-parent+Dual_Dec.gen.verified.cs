//HintName: test_constraint-parent-dual-parent+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-parent-dual-parent+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_parent_dual_parent_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCnstPrntDualPrntDualDecoder : NullDecoder<ItestCnstPrntDualPrntDualObject>
{

  internal static testCnstPrntDualPrntDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefCnstPrntDualPrntDualDecoder<TRef>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntCnstPrntDualPrntDualDecoder : NullDecoder<ItestPrntCnstPrntDualPrntDualObject>
{

  internal static testPrntCnstPrntDualPrntDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltCnstPrntDualPrntDualDecoder : NullDecoder<ItestAltCnstPrntDualPrntDualObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltCnstPrntDualPrntDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_parent_dual_parent_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_parent_dual_parent_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestCnstPrntDualPrntDualObject>(testCnstPrntDualPrntDualDecoder.Factory)
      .AddDecoder<ItestPrntCnstPrntDualPrntDualObject>(testPrntCnstPrntDualPrntDualDecoder.Factory)
      .AddDecoder<ItestAltCnstPrntDualPrntDualObject>(testAltCnstPrntDualPrntDualDecoder.Factory);
}
