//HintName: test_constraint-dom-enum+Input_Model.gen.cs
// Generated from {CurrentDirectory}constraint-dom-enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_dom_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstDomEnumInp
  : GqlpModelBase
  , ItestCnstDomEnumInp
{
  public ItestRefCnstDomEnumInp<testEnumCnstDomEnumInp>? AsEnumCnstDomEnumInpcnstDomEnumInp { get; set; }
  public ItestCnstDomEnumInpObject? As_CnstDomEnumInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstDomEnumInpObject
  : GqlpModelBase
  , ItestCnstDomEnumInpObject
{

  public testCnstDomEnumInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstDomEnumInp<TType>
  : GqlpModelBase
  , ItestRefCnstDomEnumInp<TType>
{
  public ItestRefCnstDomEnumInpObject<TType>? As_RefCnstDomEnumInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstDomEnumInpObject<TType>
  : GqlpModelBase
  , ItestRefCnstDomEnumInpObject<TType>
{
  public TType Field { get; set; }

  public testRefCnstDomEnumInpObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testJustCnstDomEnumInp
  : GqlpDomainEnum
  , ItestJustCnstDomEnumInp
{
  public new testEnumCnstDomEnumInp? Value { get; set; }
}
