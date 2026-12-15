//HintName: test_object-constraint+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}object-constraint+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_constraint_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjCnstDualEncoder<TType>(
  IEncoderRepository encoders
) : IEncoder<ItestObjCnstDualObject<TType>>
{
  private readonly Encoder<TType> _type = encoders.EncoderFor<TType>();
  public IGqlpValue Encode(ItestObjCnstDualObject<TType> input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _type)
      .AddEncoded("str", input.Str, _type);
}
