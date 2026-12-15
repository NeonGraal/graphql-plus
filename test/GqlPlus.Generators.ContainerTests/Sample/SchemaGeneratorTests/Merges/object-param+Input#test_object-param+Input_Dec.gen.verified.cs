//HintName: test_object-param+Input_Dec.gen.cs
// Generated from {CurrentDirectory}object-param+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_param_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjParamInpDecoder<TTest,TType>
{
  public TTest Test { get; set; } = default!;
  public TType Type { get; set; } = default!;
}
