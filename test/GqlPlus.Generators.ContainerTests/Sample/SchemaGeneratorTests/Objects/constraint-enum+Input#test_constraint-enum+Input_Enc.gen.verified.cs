//HintName: test_constraint-enum+Input_Enc.gen.cs
// Generated from {CurrentDirectory}constraint-enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_enum_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testCnstEnumInpEncoder : IEncoder<ItestCnstEnumInpObject>
{
  public IGqlpValue Encode(ItestCnstEnumInpObject input)
    => new GqlpUnit();

  internal static testCnstEnumInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testRefCnstEnumInpEncoder<TType>(
  IEncoderRepository encoders
) : IEncoder<ItestRefCnstEnumInpObject<TType>>
{
  private readonly Encoder<TType> _type = encoders.EncoderFor<TType>();
  public IGqlpValue Encode(ItestRefCnstEnumInpObject<TType> input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _type);
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testEnumCnstEnumInpEncoder : IEncoder<testEnumCnstEnumInp>
{
  public IGqlpValue Encode(testEnumCnstEnumInp input)
    => input.EncodeEnum("EnumCnstEnumInp");

  internal static testEnumCnstEnumInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public static class test_constraint_enum_InputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_constraint_enum_InputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCnstEnumInpObject>(testCnstEnumInpEncoder.Factory)
      .AddEncoder<testEnumCnstEnumInp>(testEnumCnstEnumInpEncoder.Factory);
}
