//HintName: test_output-param-mod-Domain_Model.gen.cs
// Generated from {CurrentDirectory}output-param-mod-Domain.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_param_mod_Domain;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testOutpParamModDmn
  : GqlpModelBase
  , ItestOutpParamModDmn
{
  public ItestOutpParamModDmnObject? As_OutpParamModDmn { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testOutpParamModDmnObject
  : GqlpModelBase
  , ItestOutpParamModDmnObject
{
  public ItestDomOutpParamModDmn? Field(IDictionary<ItestDomOutpParamModDmn, ItestInOutpParamModDmn> parameter)
    => null;
  public ItestDomOutpParamModDmn? Field()
    => null;

  public testOutpParamModDmnObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testInOutpParamModDmn
  : GqlpModelBase
  , ItestInOutpParamModDmn
{
  public string? AsString { get; set; }
  public ItestInOutpParamModDmnObject? As_InOutpParamModDmn { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testInOutpParamModDmnObject
  : GqlpModelBase
  , ItestInOutpParamModDmnObject
{
  public decimal Param { get; set; }

  public testInOutpParamModDmnObject
    ( decimal pparam
    )
  {
    Param = pparam;
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testDomOutpParamModDmn
  : GqlpDomainNumber
  , ItestDomOutpParamModDmn
{
}
