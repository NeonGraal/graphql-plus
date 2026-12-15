//HintName: test_generic-field-arg+Input_Dec.gen.cs
// Generated from {CurrentDirectory}generic-field-arg+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_arg_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcFieldArgInpDecoder<TType>
{
  public ItestRefGnrcFieldArgInp<TType> Field { get; set; } = default!;
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefGnrcFieldArgInpDecoder<TRef>
{
}
