//HintName: test_output-param-mod-Domain_Intf.gen.cs
// Generated from {CurrentDirectory}output-param-mod-Domain.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_param_mod_Domain;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestOutpParamModDmn
  : IGqlpInterfaceBase
{
  ItestOutpParamModDmnObject? As_OutpParamModDmn { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestOutpParamModDmnObject
  : IGqlpInterfaceBase
{
  ItestDomOutpParamModDmn? Field(IDictionary<ItestDomOutpParamModDmn, ItestInOutpParamModDmn> parameter);
  ItestDomOutpParamModDmn? Field();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestInOutpParamModDmn
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestInOutpParamModDmnObject? As_InOutpParamModDmn { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestInOutpParamModDmnObject
  : IGqlpInterfaceBase
{
  decimal Param { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDomOutpParamModDmn
  : IGqlpDomainNumber
{
}
