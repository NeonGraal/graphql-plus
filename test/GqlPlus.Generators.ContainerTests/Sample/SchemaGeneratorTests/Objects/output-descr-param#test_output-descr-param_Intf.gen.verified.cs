//HintName: test_output-descr-param_Intf.gen.cs
// Generated from {CurrentDirectory}output-descr-param.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_descr_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpDescrParam
  : IGqlpInterfaceBase
{
  ItestOutpDescrParamObject? As_OutpDescrParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpDescrParamObject
  : IGqlpInterfaceBase
{
  ItestFldOutpDescrParam? Field(ItestInOutpDescrParam parameter);
  ItestFldOutpDescrParam? Field();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldOutpDescrParam
  : IGqlpInterfaceBase
{
  ItestFldOutpDescrParamObject? As_FldOutpDescrParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldOutpDescrParamObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInOutpDescrParam
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestInOutpDescrParamObject? As_InOutpDescrParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInOutpDescrParamObject
  : IGqlpInterfaceBase
{
  decimal Param { get; }
}
