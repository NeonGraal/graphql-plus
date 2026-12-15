//HintName: test_constraint-dom-enum+Output_Model.gen.cs
// Generated from {CurrentDirectory}constraint-dom-enum+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_dom_enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstDomEnumOutp
  : GqlpModelBase
  , ItestCnstDomEnumOutp
{
  public ItestRefCnstDomEnumOutp<testEnumCnstDomEnumOutp>? AsEnumCnstDomEnumOutpcnstDomEnumOutp { get; set; }
  public ItestCnstDomEnumOutpObject? As_CnstDomEnumOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstDomEnumOutpObject
  : GqlpModelBase
  , ItestCnstDomEnumOutpObject
{

  public testCnstDomEnumOutpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstDomEnumOutp<TType>
  : GqlpModelBase
  , ItestRefCnstDomEnumOutp<TType>
{
  public ItestRefCnstDomEnumOutpObject<TType>? As_RefCnstDomEnumOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstDomEnumOutpObject<TType>
  : GqlpModelBase
  , ItestRefCnstDomEnumOutpObject<TType>
{
  public TType Field { get; set; }

  public testRefCnstDomEnumOutpObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testJustCnstDomEnumOutp
  : GqlpDomainEnum
  , ItestJustCnstDomEnumOutp
{
  public new testEnumCnstDomEnumOutp? Value { get; set; }
}
