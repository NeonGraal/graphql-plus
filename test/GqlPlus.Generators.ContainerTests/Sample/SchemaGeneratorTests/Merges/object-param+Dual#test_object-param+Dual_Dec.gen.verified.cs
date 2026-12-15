//HintName: test_object-param+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}object-param+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_param_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjParamDualDecoder<TTest,TType>
{
  public TTest Test { get; set; } = default!;
  public TType Type { get; set; } = default!;
}
