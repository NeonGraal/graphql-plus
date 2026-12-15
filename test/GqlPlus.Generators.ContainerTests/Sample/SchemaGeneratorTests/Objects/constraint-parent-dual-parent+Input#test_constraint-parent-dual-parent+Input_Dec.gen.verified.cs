//HintName: test_constraint-parent-dual-parent+Input_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-parent-dual-parent+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_parent_dual_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCnstPrntDualPrntInpDecoder : NullDecoder<ItestCnstPrntDualPrntInpObject>
{

  internal static testCnstPrntDualPrntInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefCnstPrntDualPrntInpDecoder<TRef>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntCnstPrntDualPrntInpDecoder : NullDecoder<ItestPrntCnstPrntDualPrntInpObject>
{

  internal static testPrntCnstPrntDualPrntInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltCnstPrntDualPrntInpDecoder : NullDecoder<ItestAltCnstPrntDualPrntInpObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltCnstPrntDualPrntInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_parent_dual_parent_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_parent_dual_parent_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestCnstPrntDualPrntInpObject>(testCnstPrntDualPrntInpDecoder.Factory)
      .AddDecoder<ItestPrntCnstPrntDualPrntInpObject>(testPrntCnstPrntDualPrntInpDecoder.Factory)
      .AddDecoder<ItestAltCnstPrntDualPrntInpObject>(testAltCnstPrntDualPrntInpDecoder.Factory);
}
