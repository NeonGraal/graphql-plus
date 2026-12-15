//HintName: test_field-mod-param+Input_Intf.gen.cs
// Generated from {CurrentDirectory}field-mod-param+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_param_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldModParamInp<TMod>
  : IGqlpInterfaceBase
{
  ItestFieldModParamInpObject<TMod>? As_FieldModParamInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldModParamInpObject<TMod>
  : IGqlpInterfaceBase
{
  IDictionary<TMod, ItestFldFieldModParamInp> Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldFieldModParamInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestFldFieldModParamInpObject? As_FldFieldModParamInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldFieldModParamInpObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
