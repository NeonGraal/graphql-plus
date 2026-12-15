//HintName: test_field-object+Input_Intf.gen.cs
// Generated from {CurrentDirectory}field-object+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_object_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldObjInp
  : IGqlpInterfaceBase
{
  ItestFieldObjInpObject? As_FieldObjInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldObjInpObject
  : IGqlpInterfaceBase
{
  ItestFldFieldObjInp Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldFieldObjInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestFldFieldObjInpObject? As_FldFieldObjInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldFieldObjInpObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
