//HintName: test_generic-field-arg+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}generic-field-arg+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_arg_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcFieldArgDualDecoder<TType>
{
  public ItestRefGnrcFieldArgDual<TType> Field { get; set; } = default!;
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefGnrcFieldArgDualDecoder<TRef>
{
}
