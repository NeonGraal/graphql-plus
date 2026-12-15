//HintName: test_generic-field+Output_Enc.gen.cs
// Generated from {CurrentDirectory}generic-field+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcFieldOutpEncoder<TType>(
  IEncoderRepository encoders
) : IEncoder<ItestGnrcFieldOutpObject<TType>>
{
  private readonly Encoder<TType> _type = encoders.EncoderFor<TType>();
  public IGqlpValue Encode(ItestGnrcFieldOutpObject<TType> input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _type);
}
