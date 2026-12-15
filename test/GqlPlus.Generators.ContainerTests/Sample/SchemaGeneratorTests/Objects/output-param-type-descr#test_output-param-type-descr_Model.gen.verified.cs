//HintName: test_output-param-type-descr_Model.gen.cs
// Generated from {CurrentDirectory}output-param-type-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_param_type_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testOutpParamTypeDescr
  : GqlpModelBase
  , ItestOutpParamTypeDescr
{
  public ItestOutpParamTypeDescrObject? As_OutpParamTypeDescr { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testOutpParamTypeDescrObject
  : GqlpModelBase
  , ItestOutpParamTypeDescrObject
{
  public ItestFldOutpParamTypeDescr? Field(ItestInOutpParamTypeDescr parameter)
    => null;
  public ItestFldOutpParamTypeDescr? Field()
    => null;

  public testOutpParamTypeDescrObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldOutpParamTypeDescr
  : GqlpModelBase
  , ItestFldOutpParamTypeDescr
{
  public ItestFldOutpParamTypeDescrObject? As_FldOutpParamTypeDescr { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testFldOutpParamTypeDescrObject
  : GqlpModelBase
  , ItestFldOutpParamTypeDescrObject
{

  public testFldOutpParamTypeDescrObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInOutpParamTypeDescr
  : GqlpModelBase
  , ItestInOutpParamTypeDescr
{
  public string? AsString { get; set; }
  public ItestInOutpParamTypeDescrObject? As_InOutpParamTypeDescr { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInOutpParamTypeDescrObject
  : GqlpModelBase
  , ItestInOutpParamTypeDescrObject
{
  public decimal Param { get; set; }

  public testInOutpParamTypeDescrObject
    ( decimal pparam
    )
  {
    Param = pparam;
  }
}
