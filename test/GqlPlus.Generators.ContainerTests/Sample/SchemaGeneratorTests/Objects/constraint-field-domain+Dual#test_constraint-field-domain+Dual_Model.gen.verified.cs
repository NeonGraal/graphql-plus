//HintName: test_constraint-field-domain+Dual_Model.gen.cs
// Generated from {CurrentDirectory}constraint-field-domain+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_field_domain_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstFieldDmnDual
  : testRefCnstFieldDmnDual<ItestDomCnstFieldDmnDual>
  , ItestCnstFieldDmnDual
{
  public ItestCnstFieldDmnDualObject? As_CnstFieldDmnDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstFieldDmnDualObject
  : testRefCnstFieldDmnDualObject<ItestDomCnstFieldDmnDual>
  , ItestCnstFieldDmnDualObject
{

  public testCnstFieldDmnDualObject
    ( ItestDomCnstFieldDmnDual pfield
    ) : base(pfield)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstFieldDmnDual<TRef>
  : GqlpModelBase
  , ItestRefCnstFieldDmnDual<TRef>
{
  public ItestRefCnstFieldDmnDualObject<TRef>? As_RefCnstFieldDmnDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstFieldDmnDualObject<TRef>
  : GqlpModelBase
  , ItestRefCnstFieldDmnDualObject<TRef>
{
  public TRef Field { get; set; }

  public testRefCnstFieldDmnDualObject
    ( TRef pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testDomCnstFieldDmnDual
  : GqlpDomainString
  , ItestDomCnstFieldDmnDual
{
}
