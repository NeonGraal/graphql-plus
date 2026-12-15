//HintName: test_parent-descr+Input_Model.gen.cs
// Generated from {CurrentDirectory}parent-descr+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntDescrInp
  : testRefPrntDescrInp
  , ItestPrntDescrInp
{
  public ItestPrntDescrInpObject? As_PrntDescrInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntDescrInpObject
  : testRefPrntDescrInpObject
  , ItestPrntDescrInpObject
{

  public testPrntDescrInpObject
    ( decimal pparent
    ) : base(pparent)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntDescrInp
  : GqlpModelBase
  , ItestRefPrntDescrInp
{
  public string? AsString { get; set; }
  public ItestRefPrntDescrInpObject? As_RefPrntDescrInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntDescrInpObject
  : GqlpModelBase
  , ItestRefPrntDescrInpObject
{
  public decimal Parent { get; set; }

  public testRefPrntDescrInpObject
    ( decimal pparent
    )
  {
    Parent = pparent;
  }
}
