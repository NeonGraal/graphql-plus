//HintName: test_output-parent-param_Intf.gen.cs
// Generated from {CurrentDirectory}output-parent-param.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_parent_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpPrntParam
  : ItestPrntOutpPrntParam
{
  ItestOutpPrntParamObject? As_OutpPrntParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpPrntParamObject
  : ItestPrntOutpPrntParamObject
{
  ItestFldOutpPrntParam? Field(ItestInOutpPrntParam parameter);
  ItestFldOutpPrntParam? Field();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntOutpPrntParam
  : IGqlpInterfaceBase
{
  ItestPrntOutpPrntParamObject? As_PrntOutpPrntParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntOutpPrntParamObject
  : IGqlpInterfaceBase
{
  ItestFldOutpPrntParam? Field(ItestPrntOutpPrntParamIn parameter);
  ItestFldOutpPrntParam? Field();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldOutpPrntParam
  : IGqlpInterfaceBase
{
  ItestFldOutpPrntParamObject? As_FldOutpPrntParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldOutpPrntParamObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInOutpPrntParam
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestInOutpPrntParamObject? As_InOutpPrntParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestInOutpPrntParamObject
  : IGqlpInterfaceBase
{
  decimal Param { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntOutpPrntParamIn
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestPrntOutpPrntParamInObject? As_PrntOutpPrntParamIn { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntOutpPrntParamInObject
  : IGqlpInterfaceBase
{
  decimal Parent { get; }
}
