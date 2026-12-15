//HintName: test_output-param_Model.gen.cs
// Generated from {CurrentDirectory}output-param.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testOutpParam
  : GqlpModelBase
  , ItestOutpParam
{
  public ItestOutpParamObject? As_OutpParam { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testOutpParamObject
  : GqlpModelBase
  , ItestOutpParamObject
{
  public ItestFldOutpParam? Field(ItestInOutpParam parameter)
    => null;
  public ItestFldOutpParam? Field()
    => null;

  public testOutpParamObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldOutpParam
  : GqlpModelBase
  , ItestFldOutpParam
{
  public ItestFldOutpParamObject? As_FldOutpParam { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldOutpParamObject
  : GqlpModelBase
  , ItestFldOutpParamObject
{

  public testFldOutpParamObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInOutpParam
  : GqlpModelBase
  , ItestInOutpParam
{
  public string? AsString { get; set; }
  public ItestInOutpParamObject? As_InOutpParam { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInOutpParamObject
  : GqlpModelBase
  , ItestInOutpParamObject
{
  public decimal Param { get; set; }

  public testInOutpParamObject
    ( decimal pparam
    )
  {
    Param = pparam;
  }
}
