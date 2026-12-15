//HintName: test_output-descr-param_Model.gen.cs
// Generated from {CurrentDirectory}output-descr-param.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_descr_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testOutpDescrParam
  : GqlpModelBase
  , ItestOutpDescrParam
{
  public ItestOutpDescrParamObject? As_OutpDescrParam { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testOutpDescrParamObject
  : GqlpModelBase
  , ItestOutpDescrParamObject
{
  public ItestFldOutpDescrParam? Field(ItestInOutpDescrParam parameter)
    => null;
  public ItestFldOutpDescrParam? Field()
    => null;

  public testOutpDescrParamObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldOutpDescrParam
  : GqlpModelBase
  , ItestFldOutpDescrParam
{
  public ItestFldOutpDescrParamObject? As_FldOutpDescrParam { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldOutpDescrParamObject
  : GqlpModelBase
  , ItestFldOutpDescrParamObject
{

  public testFldOutpDescrParamObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInOutpDescrParam
  : GqlpModelBase
  , ItestInOutpDescrParam
{
  public string? AsString { get; set; }
  public ItestInOutpDescrParamObject? As_InOutpDescrParam { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInOutpDescrParamObject
  : GqlpModelBase
  , ItestInOutpDescrParamObject
{
  public decimal Param { get; set; }

  public testInOutpDescrParamObject
    ( decimal pparam
    )
  {
    Param = pparam;
  }
}
