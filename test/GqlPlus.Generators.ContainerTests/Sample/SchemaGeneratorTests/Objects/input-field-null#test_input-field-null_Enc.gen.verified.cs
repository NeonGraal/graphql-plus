//HintName: test_input-field-null_Enc.gen.cs
// Generated from {CurrentDirectory}input-field-null.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_null;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInpFieldNullEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestInpFieldNullObject>
{
  private readonly Encoder<ItestFldInpFieldNull> _itestFldInpFieldNull = encoders.EncoderFor<ItestFldInpFieldNull>();
  public IGqlpValue Encode(ItestInpFieldNullObject input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _itestFldInpFieldNull);

  internal static testInpFieldNullEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldInpFieldNullEncoder : IEncoder<ItestFldInpFieldNullObject>
{
  public IGqlpValue Encode(ItestFldInpFieldNullObject input)
    => new GqlpUnit();

  internal static testFldInpFieldNullEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_input_field_nullEncoders
{
  public static IEncoderRepositoryBuilder Addtest_input_field_nullEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestInpFieldNullObject>(testInpFieldNullEncoder.Factory)
      .AddEncoder<ItestFldInpFieldNullObject>(testFldInpFieldNullEncoder.Factory);
}
