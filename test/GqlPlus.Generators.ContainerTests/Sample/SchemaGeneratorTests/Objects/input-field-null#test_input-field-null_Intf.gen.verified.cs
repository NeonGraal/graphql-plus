//HintName: test_input-field-null_Intf.gen.cs
// Generated from {CurrentDirectory}input-field-null.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_null;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInpFieldNull
  : IGqlpInterfaceBase
{
  ItestInpFieldNullObject? As_InpFieldNull { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInpFieldNullObject
  : IGqlpInterfaceBase
{
  ItestFldInpFieldNull? Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldInpFieldNull
  : IGqlpInterfaceBase
{
  ItestFldInpFieldNullObject? As_FldInpFieldNull { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldInpFieldNullObject
  : IGqlpInterfaceBase
{
}
