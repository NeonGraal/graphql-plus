//HintName: test_parent-alt+Input_Model.gen.cs
// Generated from {CurrentDirectory}parent-alt+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_alt_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntAltInp
  : testRefPrntAltInp
  , ItestPrntAltInp
{
  public decimal? AsNumber { get; set; }
  public ItestPrntAltInpObject? As_PrntAltInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntAltInpObject
  : testRefPrntAltInpObject
  , ItestPrntAltInpObject
{

  public testPrntAltInpObject
    ( decimal pparent
    ) : base(pparent)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntAltInp
  : GqlpModelBase
  , ItestRefPrntAltInp
{
  public string? AsString { get; set; }
  public ItestRefPrntAltInpObject? As_RefPrntAltInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntAltInpObject
  : GqlpModelBase
  , ItestRefPrntAltInpObject
{
  public decimal Parent { get; set; }

  public testRefPrntAltInpObject
    ( decimal pparent
    )
  {
    Parent = pparent;
  }
}
