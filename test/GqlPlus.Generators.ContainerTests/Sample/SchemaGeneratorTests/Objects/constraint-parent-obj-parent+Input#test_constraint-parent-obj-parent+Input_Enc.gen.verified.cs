//HintName: test_constraint-parent-obj-parent+Input_Enc.gen.cs
// Generated from {CurrentDirectory}constraint-parent-obj-parent+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_parent_obj_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCnstPrntObjPrntInpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestCnstPrntObjPrntInpObject>
{
  private readonly Encoder<ItestRefCnstPrntObjPrntInpObject<ItestAltCnstPrntObjPrntInp>> _itestRefCnstPrntObjPrntInp = encoders.EncoderFor<ItestRefCnstPrntObjPrntInpObject<ItestAltCnstPrntObjPrntInp>>();
  public IGqlpValue Encode(ItestCnstPrntObjPrntInpObject input)
    => _itestRefCnstPrntObjPrntInp.Encode(input);

  internal static testCnstPrntObjPrntInpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefCnstPrntObjPrntInpEncoder<TRef> : IEncoder<ItestRefCnstPrntObjPrntInpObject<TRef>>
{
  public IGqlpValue Encode(ItestRefCnstPrntObjPrntInpObject<TRef> input)
    => new GqlpUnit();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntCnstPrntObjPrntInpEncoder : IEncoder<ItestPrntCnstPrntObjPrntInpObject>
{
  public IGqlpValue Encode(ItestPrntCnstPrntObjPrntInpObject input)
    => new GqlpUnit();

  internal static testPrntCnstPrntObjPrntInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltCnstPrntObjPrntInpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestAltCnstPrntObjPrntInpObject>
{
  private readonly Encoder<ItestPrntCnstPrntObjPrntInpObject> _itestPrntCnstPrntObjPrntInp = encoders.EncoderFor<ItestPrntCnstPrntObjPrntInpObject>();
  public IGqlpValue Encode(ItestAltCnstPrntObjPrntInpObject input)
    => _itestPrntCnstPrntObjPrntInp.Encode(input)
      .Add("alt", input.Alt.Encode());

  internal static testAltCnstPrntObjPrntInpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_parent_obj_parent_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_constraint_parent_obj_parent_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCnstPrntObjPrntInpObject>(testCnstPrntObjPrntInpEncoder.Factory)
      .AddEncoder<ItestPrntCnstPrntObjPrntInpObject>(testPrntCnstPrntObjPrntInpEncoder.Factory)
      .AddEncoder<ItestAltCnstPrntObjPrntInpObject>(testAltCnstPrntObjPrntInpEncoder.Factory);
}
