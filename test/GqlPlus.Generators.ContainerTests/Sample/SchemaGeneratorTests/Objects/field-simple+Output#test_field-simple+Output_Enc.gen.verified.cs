//HintName: test_field-simple+Output_Enc.gen.cs
// Generated from {CurrentDirectory}field-simple+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_simple_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldSmplOutpEncoder : IEncoder<ItestFieldSmplOutpObject>
{
  public IGqlpValue Encode(ItestFieldSmplOutpObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testFieldSmplOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_simple_OutputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_simple_OutputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldSmplOutpObject>(testFieldSmplOutpEncoder.Factory);
}
