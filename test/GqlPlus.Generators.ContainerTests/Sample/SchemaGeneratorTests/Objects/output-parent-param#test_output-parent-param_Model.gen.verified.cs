//HintName: test_output-parent-param_Model.gen.cs
// Generated from {CurrentDirectory}output-parent-param.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_parent_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testOutpPrntParam
  : testPrntOutpPrntParam
  , ItestOutpPrntParam
{
  public ItestOutpPrntParamObject? As_OutpPrntParam { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testOutpPrntParamObject
  : testPrntOutpPrntParamObject
  , ItestOutpPrntParamObject
{
  public ItestFldOutpPrntParam? Field(ItestInOutpPrntParam parameter)
    => null;
  public ItestFldOutpPrntParam? Field()
    => null;

  public testOutpPrntParamObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntOutpPrntParam
  : GqlpModelBase
  , ItestPrntOutpPrntParam
{
  public ItestPrntOutpPrntParamObject? As_PrntOutpPrntParam { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntOutpPrntParamObject
  : GqlpModelBase
  , ItestPrntOutpPrntParamObject
{
  public ItestFldOutpPrntParam? Field(ItestPrntOutpPrntParamIn parameter)
    => null;
  public ItestFldOutpPrntParam? Field()
    => null;

  public testPrntOutpPrntParamObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldOutpPrntParam
  : GqlpModelBase
  , ItestFldOutpPrntParam
{
  public ItestFldOutpPrntParamObject? As_FldOutpPrntParam { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldOutpPrntParamObject
  : GqlpModelBase
  , ItestFldOutpPrntParamObject
{

  public testFldOutpPrntParamObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInOutpPrntParam
  : GqlpModelBase
  , ItestInOutpPrntParam
{
  public string? AsString { get; set; }
  public ItestInOutpPrntParamObject? As_InOutpPrntParam { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInOutpPrntParamObject
  : GqlpModelBase
  , ItestInOutpPrntParamObject
{
  public decimal Param { get; set; }

  public testInOutpPrntParamObject
    ( decimal pparam
    )
  {
    Param = pparam;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntOutpPrntParamIn
  : GqlpModelBase
  , ItestPrntOutpPrntParamIn
{
  public string? AsString { get; set; }
  public ItestPrntOutpPrntParamInObject? As_PrntOutpPrntParamIn { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntOutpPrntParamInObject
  : GqlpModelBase
  , ItestPrntOutpPrntParamInObject
{
  public decimal Parent { get; set; }

  public testPrntOutpPrntParamInObject
    ( decimal pparent
    )
  {
    Parent = pparent;
  }
}
