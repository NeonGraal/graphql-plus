//HintName: test_constraint-alt-domain+Input_Model.gen.cs
// Generated from {CurrentDirectory}constraint-alt-domain+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_domain_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltDmnInp
  : GqlpModelBase
  , ItestCnstAltDmnInp
{
  public ItestRefCnstAltDmnInp<ItestDomCnstAltDmnInp>? AsRefCnstAltDmnInp { get; set; }
  public ItestCnstAltDmnInpObject? As_CnstAltDmnInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltDmnInpObject
  : GqlpModelBase
  , ItestCnstAltDmnInpObject
{

  public testCnstAltDmnInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstAltDmnInp<TRef>
  : GqlpModelBase
  , ItestRefCnstAltDmnInp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefCnstAltDmnInpObject<TRef>? As_RefCnstAltDmnInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstAltDmnInpObject<TRef>
  : GqlpModelBase
  , ItestRefCnstAltDmnInpObject<TRef>
{

  public testRefCnstAltDmnInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDomCnstAltDmnInp
  : GqlpDomainString
  , ItestDomCnstAltDmnInp
{
}
