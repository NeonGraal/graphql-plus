//HintName: test_output-param_Intf.gen.cs
// Generated from {CurrentDirectory}output-param.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpParam
  : IGqlpInterfaceBase
{
  ItestOutpParamObject? As_OutpParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpParamObject
  : IGqlpInterfaceBase
{
  ItestFldOutpParam? Field(ItestInOutpParam parameter);
  ItestFldOutpParam? Field();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldOutpParam
  : IGqlpInterfaceBase
{
  ItestFldOutpParamObject? As_FldOutpParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldOutpParamObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInOutpParam
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestInOutpParamObject? As_InOutpParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInOutpParamObject
  : IGqlpInterfaceBase
{
  decimal Param { get; }
}
