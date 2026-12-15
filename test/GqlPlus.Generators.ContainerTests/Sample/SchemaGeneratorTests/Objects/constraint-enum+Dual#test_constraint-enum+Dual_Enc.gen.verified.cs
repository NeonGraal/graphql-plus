//HintName: test_constraint-enum+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}constraint-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_enum_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCnstEnumDualEncoder : IEncoder<ItestCnstEnumDualObject>
{
  public IGqlpValue Encode(ItestCnstEnumDualObject input)
    => new GqlpUnit();

  internal static testCnstEnumDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefCnstEnumDualEncoder<TType>(
  IEncoderRepository encoders
) : IEncoder<ItestRefCnstEnumDualObject<TType>>
{
  private readonly Encoder<TType> _type = encoders.EncoderFor<TType>();
  public IGqlpValue Encode(ItestRefCnstEnumDualObject<TType> input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _type);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumCnstEnumDualEncoder : IEncoder<testEnumCnstEnumDual>
{
  public IGqlpValue Encode(testEnumCnstEnumDual input)
    => input.EncodeEnum("EnumCnstEnumDual");

  internal static testEnumCnstEnumDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_constraint_enum_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_constraint_enum_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCnstEnumDualObject>(testCnstEnumDualEncoder.Factory)
      .AddEncoder<testEnumCnstEnumDual>(testEnumCnstEnumDualEncoder.Factory);
}
