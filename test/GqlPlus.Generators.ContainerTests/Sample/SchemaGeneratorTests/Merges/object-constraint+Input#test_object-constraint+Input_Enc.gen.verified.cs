//HintName: test_object-constraint+Input_Enc.gen.cs
// Generated from {CurrentDirectory}object-constraint+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_constraint_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjCnstInpEncoder<TType>(
  IEncoderRepository encoders
) : IEncoder<ItestObjCnstInpObject<TType>>
{
  private readonly Encoder<TType> _type = encoders.EncoderFor<TType>();
  public IGqlpValue Encode(ItestObjCnstInpObject<TType> input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _type)
      .AddEncoded("str", input.Str, _type);
}
