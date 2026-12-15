//HintName: test_output-param-mod-param_Intf.gen.cs
// Generated from {CurrentDirectory}output-param-mod-param.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_param_mod_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpParamModParam<TMod>
  : IGqlpInterfaceBase
{
  ItestOutpParamModParamObject<TMod>? As_OutpParamModParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpParamModParamObject<TMod>
  : IGqlpInterfaceBase
{
  ItestDomOutpParamModParam? Field(IDictionary<TMod, ItestInOutpParamModParam> parameter);
  ItestDomOutpParamModParam? Field();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInOutpParamModParam
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestInOutpParamModParamObject? As_InOutpParamModParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInOutpParamModParamObject
  : IGqlpInterfaceBase
{
  decimal Param { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDomOutpParamModParam
  : IGqlpDomainNumber
{
}
