//HintName: test_generic-field-arg+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}generic-field-arg+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_arg_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcFieldArgDualEncoder<TType>(
  IEncoderRepository encoders
) : IEncoder<ItestGnrcFieldArgDualObject<TType>>
{
  private readonly Encoder<ItestRefGnrcFieldArgDual<TType>> _itestRefGnrcFieldArgDual = encoders.EncoderFor<ItestRefGnrcFieldArgDual<TType>>();
  public IGqlpValue Encode(ItestGnrcFieldArgDualObject<TType> input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _itestRefGnrcFieldArgDual);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefGnrcFieldArgDualEncoder<TRef> : IEncoder<ItestRefGnrcFieldArgDualObject<TRef>>
{
  public IGqlpValue Encode(ItestRefGnrcFieldArgDualObject<TRef> input)
    => new GqlpUnit();
}
