//HintName: test_field-mod-param+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}field-mod-param+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_param_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldModParamDual<TMod>
  : IGqlpInterfaceBase
{
  ItestFieldModParamDualObject<TMod>? As_FieldModParamDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldModParamDualObject<TMod>
  : IGqlpInterfaceBase
{
  IDictionary<TMod, ItestFldFieldModParamDual> Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldFieldModParamDual
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestFldFieldModParamDualObject? As_FldFieldModParamDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldFieldModParamDualObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
