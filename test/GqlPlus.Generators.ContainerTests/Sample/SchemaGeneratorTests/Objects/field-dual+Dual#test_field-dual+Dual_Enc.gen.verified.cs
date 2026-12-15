//HintName: test_field-dual+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}field-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldDualDualEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestFieldDualDualObject>
{
  private readonly Encoder<ItestFldFieldDualDual> _itestFldFieldDualDual = encoders.EncoderFor<ItestFldFieldDualDual>();
  public IGqlpValue Encode(ItestFieldDualDualObject input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _itestFldFieldDualDual);

  internal static testFieldDualDualEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldFieldDualDualEncoder : IEncoder<ItestFldFieldDualDualObject>
{
  public IGqlpValue Encode(ItestFldFieldDualDualObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testFldFieldDualDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_dual_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_dual_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldDualDualObject>(testFieldDualDualEncoder.Factory)
      .AddEncoder<ItestFldFieldDualDualObject>(testFldFieldDualDualEncoder.Factory);
}
