//HintName: test_field-object+Output_Intf.gen.cs
// Generated from {CurrentDirectory}field-object+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_object_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldObjOutp
  : IGqlpInterfaceBase
{
  ItestFieldObjOutpObject? As_FieldObjOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldObjOutpObject
  : IGqlpInterfaceBase
{
  ItestFldFieldObjOutp Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldFieldObjOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestFldFieldObjOutpObject? As_FldFieldObjOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldFieldObjOutpObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
