//HintName: test_constraint-alt-obj+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-alt-obj+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_obj_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testCnstAltObjDualDecoder : NullDecoder<ItestCnstAltObjDualObject>
{

  internal static testCnstAltObjDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testRefCnstAltObjDualDecoder<TRef>
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testPrntCnstAltObjDualDecoder : NullDecoder<ItestPrntCnstAltObjDualObject>
{

  internal static testPrntCnstAltObjDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testAltCnstAltObjDualDecoder : NullDecoder<ItestAltCnstAltObjDualObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltCnstAltObjDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public static class test_constraint_alt_obj_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_alt_obj_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestCnstAltObjDualObject>(testCnstAltObjDualDecoder.Factory)
      .AddDecoder<ItestPrntCnstAltObjDualObject>(testPrntCnstAltObjDualDecoder.Factory)
      .AddDecoder<ItestAltCnstAltObjDualObject>(testAltCnstAltObjDualDecoder.Factory);
}
