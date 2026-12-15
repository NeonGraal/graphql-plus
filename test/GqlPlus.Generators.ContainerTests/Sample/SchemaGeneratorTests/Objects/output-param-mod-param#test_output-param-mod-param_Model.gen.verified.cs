//HintName: test_output-param-mod-param_Model.gen.cs
// Generated from {CurrentDirectory}output-param-mod-param.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_output_param_mod_param;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testOutpParamModParam<TMod>
  : GqlpModelBase
  , ItestOutpParamModParam<TMod>
{
  public ItestOutpParamModParamObject<TMod>? As_OutpParamModParam { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testOutpParamModParamObject<TMod>
  : GqlpModelBase
  , ItestOutpParamModParamObject<TMod>
{
  public ItestDomOutpParamModParam? Field(IDictionary<TMod, ItestInOutpParamModParam> parameter)
    => null;
  public ItestDomOutpParamModParam? Field()
    => null;

  public testOutpParamModParamObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInOutpParamModParam
  : GqlpModelBase
  , ItestInOutpParamModParam
{
  public string? AsString { get; set; }
  public ItestInOutpParamModParamObject? As_InOutpParamModParam { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testInOutpParamModParamObject
  : GqlpModelBase
  , ItestInOutpParamModParamObject
{
  public decimal Param { get; set; }

  public testInOutpParamModParamObject
    ( decimal pparam
    )
  {
    Param = pparam;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDomOutpParamModParam
  : GqlpDomainNumber
  , ItestDomOutpParamModParam
{
}
