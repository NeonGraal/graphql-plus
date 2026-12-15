//HintName: test_constraint-alt-dual+Input_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-alt-dual+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_dual_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCnstAltDualInpDecoder : NullDecoder<ItestCnstAltDualInpObject>
{

  internal static testCnstAltDualInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefCnstAltDualInpDecoder<TRef>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntCnstAltDualInpDecoder : NullDecoder<ItestPrntCnstAltDualInpObject>
{

  internal static testPrntCnstAltDualInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltCnstAltDualInpDecoder : NullDecoder<ItestAltCnstAltDualInpObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltCnstAltDualInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_alt_dual_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_alt_dual_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestCnstAltDualInpObject>(testCnstAltDualInpDecoder.Factory)
      .AddDecoder<ItestPrntCnstAltDualInpObject>(testPrntCnstAltDualInpDecoder.Factory)
      .AddDecoder<ItestAltCnstAltDualInpObject>(testAltCnstAltDualInpDecoder.Factory);
}
