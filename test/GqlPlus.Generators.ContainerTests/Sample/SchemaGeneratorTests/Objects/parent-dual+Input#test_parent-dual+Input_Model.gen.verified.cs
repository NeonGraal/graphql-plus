//HintName: test_parent-dual+Input_Model.gen.cs
// Generated from {CurrentDirectory}parent-dual+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_dual_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntDualInp
  : testRefPrntDualInp
  , ItestPrntDualInp
{
  public ItestPrntDualInpObject? As_PrntDualInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntDualInpObject
  : testRefPrntDualInpObject
  , ItestPrntDualInpObject
{

  public testPrntDualInpObject
    ( decimal pparent
    ) : base(pparent)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntDualInp
  : GqlpModelBase
  , ItestRefPrntDualInp
{
  public string? AsString { get; set; }
  public ItestRefPrntDualInpObject? As_RefPrntDualInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntDualInpObject
  : GqlpModelBase
  , ItestRefPrntDualInpObject
{
  public decimal Parent { get; set; }

  public testRefPrntDualInpObject
    ( decimal pparent
    )
  {
    Parent = pparent;
  }
}
