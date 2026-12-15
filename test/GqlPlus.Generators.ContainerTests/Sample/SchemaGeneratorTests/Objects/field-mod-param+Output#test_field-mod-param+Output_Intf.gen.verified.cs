//HintName: test_field-mod-param+Output_Intf.gen.cs
// Generated from {CurrentDirectory}field-mod-param+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_mod_param_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldModParamOutp<TMod>
  : IGqlpInterfaceBase
{
  ItestFieldModParamOutpObject<TMod>? As_FieldModParamOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFieldModParamOutpObject<TMod>
  : IGqlpInterfaceBase
{
  IDictionary<TMod, ItestFldFieldModParamOutp> Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldFieldModParamOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestFldFieldModParamOutpObject? As_FldFieldModParamOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldFieldModParamOutpObject
  : IGqlpInterfaceBase
{
  decimal Field { get; }
}
