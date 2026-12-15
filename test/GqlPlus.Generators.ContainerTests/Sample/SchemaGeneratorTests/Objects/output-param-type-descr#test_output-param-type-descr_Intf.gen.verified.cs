//HintName: test_output-param-type-descr_Intf.gen.cs
// Generated from {CurrentDirectory}output-param-type-descr.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_param_type_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpParamTypeDescr
  : IGqlpInterfaceBase
{
  ItestOutpParamTypeDescrObject? As_OutpParamTypeDescr { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpParamTypeDescrObject
  : IGqlpInterfaceBase
{
  ItestFldOutpParamTypeDescr? Field(ItestInOutpParamTypeDescr parameter);
  ItestFldOutpParamTypeDescr? Field();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldOutpParamTypeDescr
  : IGqlpInterfaceBase
{
  ItestFldOutpParamTypeDescrObject? As_FldOutpParamTypeDescr { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldOutpParamTypeDescrObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInOutpParamTypeDescr
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestInOutpParamTypeDescrObject? As_InOutpParamTypeDescr { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInOutpParamTypeDescrObject
  : IGqlpInterfaceBase
{
  decimal Param { get; }
}
