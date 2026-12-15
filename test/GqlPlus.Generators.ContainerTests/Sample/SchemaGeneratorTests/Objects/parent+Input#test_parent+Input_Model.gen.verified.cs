//HintName: test_parent+Input_Model.gen.cs
// Generated from {CurrentDirectory}parent+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntInp
  : testRefPrntInp
  , ItestPrntInp
{
  public ItestPrntInpObject? As_PrntInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntInpObject
  : testRefPrntInpObject
  , ItestPrntInpObject
{

  public testPrntInpObject
    ( decimal pparent
    ) : base(pparent)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntInp
  : GqlpModelBase
  , ItestRefPrntInp
{
  public string? AsString { get; set; }
  public ItestRefPrntInpObject? As_RefPrntInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntInpObject
  : GqlpModelBase
  , ItestRefPrntInpObject
{
  public decimal Parent { get; set; }

  public testRefPrntInpObject
    ( decimal pparent
    )
  {
    Parent = pparent;
  }
}
