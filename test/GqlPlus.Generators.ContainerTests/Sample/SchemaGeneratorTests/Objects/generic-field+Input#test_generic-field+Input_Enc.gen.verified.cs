//HintName: test_generic-field+Input_Enc.gen.cs
// Generated from {CurrentDirectory}generic-field+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcFieldInpEncoder<TType>(
  IEncoderRepository encoders
) : IEncoder<ItestGnrcFieldInpObject<TType>>
{
  private readonly Encoder<TType> _type = encoders.EncoderFor<TType>();
  public IGqlpValue Encode(ItestGnrcFieldInpObject<TType> input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _type);
}
