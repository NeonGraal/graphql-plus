//HintName: test_field+Output_Enc.gen.cs
// Generated from {CurrentDirectory}field+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldOutpEncoder : IEncoder<ItestFieldOutpObject>
{
  public IGqlpValue Encode(ItestFieldOutpObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testFieldOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_OutputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_OutputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldOutpObject>(testFieldOutpEncoder.Factory);
}
