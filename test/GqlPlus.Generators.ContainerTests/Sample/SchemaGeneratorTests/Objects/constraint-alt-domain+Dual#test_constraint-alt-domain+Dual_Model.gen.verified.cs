//HintName: test_constraint-alt-domain+Dual_Model.gen.cs
// Generated from {CurrentDirectory}constraint-alt-domain+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_domain_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltDmnDual
  : GqlpModelBase
  , ItestCnstAltDmnDual
{
  public ItestRefCnstAltDmnDual<ItestDomCnstAltDmnDual>? AsRefCnstAltDmnDual { get; set; }
  public ItestCnstAltDmnDualObject? As_CnstAltDmnDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltDmnDualObject
  : GqlpModelBase
  , ItestCnstAltDmnDualObject
{

  public testCnstAltDmnDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstAltDmnDual<TRef>
  : GqlpModelBase
  , ItestRefCnstAltDmnDual<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefCnstAltDmnDualObject<TRef>? As_RefCnstAltDmnDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstAltDmnDualObject<TRef>
  : GqlpModelBase
  , ItestRefCnstAltDmnDualObject<TRef>
{

  public testRefCnstAltDmnDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDomCnstAltDmnDual
  : GqlpDomainString
  , ItestDomCnstAltDmnDual
{
}
