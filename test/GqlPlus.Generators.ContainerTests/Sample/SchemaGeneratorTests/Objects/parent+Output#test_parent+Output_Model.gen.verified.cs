//HintName: test_parent+Output_Model.gen.cs
// Generated from {CurrentDirectory}parent+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntOutp
  : testRefPrntOutp
  , ItestPrntOutp
{
  public ItestPrntOutpObject? As_PrntOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntOutpObject
  : testRefPrntOutpObject
  , ItestPrntOutpObject
{

  public testPrntOutpObject
    ( decimal pparent
    ) : base(pparent)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntOutp
  : GqlpModelBase
  , ItestRefPrntOutp
{
  public string? AsString { get; set; }
  public ItestRefPrntOutpObject? As_RefPrntOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntOutpObject
  : GqlpModelBase
  , ItestRefPrntOutpObject
{
  public decimal Parent { get; set; }

  public testRefPrntOutpObject
    ( decimal pparent
    )
  {
    Parent = pparent;
  }
}
