//HintName: test_output-param-descr_Intf.gen.cs
// Generated from {CurrentDirectory}output-param-descr.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_param_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpParamDescr
  : IGqlpInterfaceBase
{
  ItestOutpParamDescrObject? As_OutpParamDescr { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpParamDescrObject
  : IGqlpInterfaceBase
{
  ItestFldOutpParamDescr? Field(ItestInOutpParamDescr parameter);
  ItestFldOutpParamDescr? Field();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldOutpParamDescr
  : IGqlpInterfaceBase
{
  ItestFldOutpParamDescrObject? As_FldOutpParamDescr { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldOutpParamDescrObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInOutpParamDescr
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestInOutpParamDescrObject? As_InOutpParamDescr { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInOutpParamDescrObject
  : IGqlpInterfaceBase
{
  decimal Param { get; }
}
