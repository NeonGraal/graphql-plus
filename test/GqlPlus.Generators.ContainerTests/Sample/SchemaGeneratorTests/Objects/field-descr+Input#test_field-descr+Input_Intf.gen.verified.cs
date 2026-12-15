//HintName: test_field-descr+Input_Intf.gen.cs
// Generated from {CurrentDirectory}field-descr+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldDescrInp
  : IGqlpInterfaceBase
{
  ItestFieldDescrInpObject? As_FieldDescrInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldDescrInpObject
  : IGqlpInterfaceBase
{
  string Field { get; }
}
