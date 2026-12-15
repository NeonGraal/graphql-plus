//HintName: test_object-field+Output_Intf.gen.cs
// Generated from {CurrentDirectory}object-field+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldOutp
  : IGqlpInterfaceBase
{
  ItestObjFieldOutpObject? As_ObjFieldOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestObjFieldOutpObject
  : IGqlpInterfaceBase
{
  ItestFldObjFieldOutp Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldObjFieldOutp
  : IGqlpInterfaceBase
{
  ItestFldObjFieldOutpObject? As_FldObjFieldOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldObjFieldOutpObject
  : IGqlpInterfaceBase
{
}
