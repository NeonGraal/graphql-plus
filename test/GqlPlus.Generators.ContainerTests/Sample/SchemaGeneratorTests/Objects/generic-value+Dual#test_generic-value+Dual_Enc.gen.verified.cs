//HintName: test_generic-value+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}generic-value+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_value_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testGnrcValueDualEncoder : IEncoder<ItestGnrcValueDualObject>
{
  public IGqlpValue Encode(ItestGnrcValueDualObject input)
    => new GqlpUnit();

  internal static testGnrcValueDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testRefGnrcValueDualEncoder<TType>(
  IEncoderRepository encoders
) : IEncoder<ItestRefGnrcValueDualObject<TType>>
{
  private readonly Encoder<TType> _type = encoders.EncoderFor<TType>();
  public IGqlpValue Encode(ItestRefGnrcValueDualObject<TType> input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _type);
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testEnumGnrcValueDualEncoder : IEncoder<testEnumGnrcValueDual>
{
  public IGqlpValue Encode(testEnumGnrcValueDual input)
    => input.EncodeEnum("EnumGnrcValueDual");

  internal static testEnumGnrcValueDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public static class test_generic_value_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_generic_value_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestGnrcValueDualObject>(testGnrcValueDualEncoder.Factory)
      .AddEncoder<testEnumGnrcValueDual>(testEnumGnrcValueDualEncoder.Factory);
}
