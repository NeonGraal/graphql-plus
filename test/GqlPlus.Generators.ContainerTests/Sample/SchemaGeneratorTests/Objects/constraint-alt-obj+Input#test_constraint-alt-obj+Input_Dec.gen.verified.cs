//HintName: test_constraint-alt-obj+Input_Dec.gen.cs
// Generated from {CurrentDirectory}constraint-alt-obj+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_obj_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCnstAltObjInpDecoder : NullDecoder<ItestCnstAltObjInpObject>
{

  internal static testCnstAltObjInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefCnstAltObjInpDecoder<TRef>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntCnstAltObjInpDecoder : NullDecoder<ItestPrntCnstAltObjInpObject>
{

  internal static testPrntCnstAltObjInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltCnstAltObjInpDecoder : NullDecoder<ItestAltCnstAltObjInpObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltCnstAltObjInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_alt_obj_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_constraint_alt_obj_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestCnstAltObjInpObject>(testCnstAltObjInpDecoder.Factory)
      .AddDecoder<ItestPrntCnstAltObjInpObject>(testPrntCnstAltObjInpDecoder.Factory)
      .AddDecoder<ItestAltCnstAltObjInpObject>(testAltCnstAltObjInpDecoder.Factory);
}
