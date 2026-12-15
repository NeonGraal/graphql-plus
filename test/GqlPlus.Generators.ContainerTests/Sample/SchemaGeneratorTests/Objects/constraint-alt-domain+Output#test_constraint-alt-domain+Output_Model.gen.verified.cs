//HintName: test_constraint-alt-domain+Output_Model.gen.cs
// Generated from {CurrentDirectory}constraint-alt-domain+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_domain_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltDmnOutp
  : GqlpModelBase
  , ItestCnstAltDmnOutp
{
  public ItestRefCnstAltDmnOutp<ItestDomCnstAltDmnOutp>? AsRefCnstAltDmnOutp { get; set; }
  public ItestCnstAltDmnOutpObject? As_CnstAltDmnOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstAltDmnOutpObject
  : GqlpModelBase
  , ItestCnstAltDmnOutpObject
{

  public testCnstAltDmnOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstAltDmnOutp<TRef>
  : GqlpModelBase
  , ItestRefCnstAltDmnOutp<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefCnstAltDmnOutpObject<TRef>? As_RefCnstAltDmnOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstAltDmnOutpObject<TRef>
  : GqlpModelBase
  , ItestRefCnstAltDmnOutpObject<TRef>
{

  public testRefCnstAltDmnOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDomCnstAltDmnOutp
  : GqlpDomainString
  , ItestDomCnstAltDmnOutp
{
}
