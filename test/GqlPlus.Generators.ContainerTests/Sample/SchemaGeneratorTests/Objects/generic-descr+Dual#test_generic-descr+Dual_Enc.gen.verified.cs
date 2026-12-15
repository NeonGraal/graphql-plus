//HintName: test_generic-descr+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}generic-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcDescrDualEncoder<TType>(
  IEncoderRepository encoders
) : IEncoder<ItestGnrcDescrDualObject<TType>>
{
  private readonly Encoder<TType> _type = encoders.EncoderFor<TType>();
  public IGqlpValue Encode(ItestGnrcDescrDualObject<TType> input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _type);
}
