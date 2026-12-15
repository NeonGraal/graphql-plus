//HintName: test_generic-field+Input_Dec.gen.cs
// Generated from {CurrentDirectory}generic-field+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class testGnrcFieldInpDecoder<TType>
{
  public TType Field { get; set; } = default!;
}
