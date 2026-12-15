//HintName: test_output-field-param_Intf.gen.cs
// Generated from {CurrentDirectory}output-field-param.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_field_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpFieldParam
  : IGqlpInterfaceBase
{
  ItestOutpFieldParamObject? As_OutpFieldParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpFieldParamObject
  : IGqlpInterfaceBase
{
  ItestFldOutpFieldParam? Field(ItestOutpFieldParam1 parameter);
  ItestFldOutpFieldParam? Field();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpFieldParam1
  : IGqlpInterfaceBase
{
  ItestOutpFieldParam1Object? As_OutpFieldParam1 { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpFieldParam1Object
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpFieldParam2
  : IGqlpInterfaceBase
{
  ItestOutpFieldParam2Object? As_OutpFieldParam2 { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestOutpFieldParam2Object
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldOutpFieldParam
  : IGqlpInterfaceBase
{
  ItestFldOutpFieldParamObject? As_FldOutpFieldParam { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestFldOutpFieldParamObject
  : IGqlpInterfaceBase
{
}
