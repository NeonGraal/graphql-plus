//HintName: test_output-param-descr_Model.gen.cs
// Generated from {CurrentDirectory}output-param-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_param_descr;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testOutpParamDescr
  : GqlpModelBase
  , ItestOutpParamDescr
{
  public ItestOutpParamDescrObject? As_OutpParamDescr { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testOutpParamDescrObject
  : GqlpModelBase
  , ItestOutpParamDescrObject
{
  public ItestFldOutpParamDescr? Field(ItestInOutpParamDescr parameter)
    => null;
  public ItestFldOutpParamDescr? Field()
    => null;

  public testOutpParamDescrObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFldOutpParamDescr
  : GqlpModelBase
  , ItestFldOutpParamDescr
{
  public ItestFldOutpParamDescrObject? As_FldOutpParamDescr { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFldOutpParamDescrObject
  : GqlpModelBase
  , ItestFldOutpParamDescrObject
{

  public testFldOutpParamDescrObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testInOutpParamDescr
  : GqlpModelBase
  , ItestInOutpParamDescr
{
  public string? AsString { get; set; }
  public ItestInOutpParamDescrObject? As_InOutpParamDescr { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testInOutpParamDescrObject
  : GqlpModelBase
  , ItestInOutpParamDescrObject
{
  public decimal Param { get; set; }

  public testInOutpParamDescrObject
    ( decimal pparam
    )
  {
    Param = pparam;
  }
}
