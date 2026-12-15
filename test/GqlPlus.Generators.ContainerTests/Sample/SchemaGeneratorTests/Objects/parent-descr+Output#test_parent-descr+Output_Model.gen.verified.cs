//HintName: test_parent-descr+Output_Model.gen.cs
// Generated from {CurrentDirectory}parent-descr+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_descr_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testPrntDescrOutp
  : testRefPrntDescrOutp
  , ItestPrntDescrOutp
{
  public ItestPrntDescrOutpObject? As_PrntDescrOutp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testPrntDescrOutpObject
  : testRefPrntDescrOutpObject
  , ItestPrntDescrOutpObject
{

  public testPrntDescrOutpObject
    ( decimal pparent
    ) : base(pparent)
  {
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefPrntDescrOutp
  : GqlpModelBase
  , ItestRefPrntDescrOutp
{
  public string? AsString { get; set; }
  public ItestRefPrntDescrOutpObject? As_RefPrntDescrOutp { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testRefPrntDescrOutpObject
  : GqlpModelBase
  , ItestRefPrntDescrOutpObject
{
  public decimal Parent { get; set; }

  public testRefPrntDescrOutpObject
    ( decimal pparent
    )
  {
    Parent = pparent;
  }
}
