//HintName: test_object-alt+Output_Intf.gen.cs
// Generated from {CurrentDirectory}object-alt+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltOutp
  : IGqlpInterfaceBase
{
  ItestObjAltOutpType? AsObjAltOutpType { get; }
  ItestObjAltOutpObject? As_ObjAltOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltOutpType
  : IGqlpInterfaceBase
{
  ItestObjAltOutpTypeObject? As_ObjAltOutpType { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltOutpTypeObject
  : IGqlpInterfaceBase
{
}
