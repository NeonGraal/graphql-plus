//HintName: test_object-alt-enum+Output_Intf.gen.cs
// Generated from {CurrentDirectory}object-alt-enum+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjAltEnumOutp
  : IGqlpInterfaceBase
{
  bool? AsBooleantrue { get; }
  bool? AsBooleanfalse { get; }
  ItestObjAltEnumOutpObject? As_ObjAltEnumOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjAltEnumOutpObject
  : IGqlpInterfaceBase
{
}
