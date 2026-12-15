//HintName: test_object-param-dup+Input_Dec.gen.cs
// Generated from {CurrentDirectory}object-param-dup+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_param_dup_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjParamDupInpDecoder<TTest>
{
  public TTest Test { get; set; } = default!;
  public TTest Type { get; set; } = default!;
}
