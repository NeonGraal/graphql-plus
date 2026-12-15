//HintName: test_parent-field+Output_Model.gen.cs
// Generated from {CurrentDirectory}parent-field+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_field_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntFieldOutp
  : testRefPrntFieldOutp
  , ItestPrntFieldOutp
{
  public ItestPrntFieldOutpObject? As_PrntFieldOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntFieldOutpObject
  : testRefPrntFieldOutpObject
  , ItestPrntFieldOutpObject
{
  public decimal Field { get; set; }

  public testPrntFieldOutpObject
    ( decimal pparent
    , decimal pfield
    ) : base(pparent)
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntFieldOutp
  : GqlpModelBase
  , ItestRefPrntFieldOutp
{
  public string? AsString { get; set; }
  public ItestRefPrntFieldOutpObject? As_RefPrntFieldOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntFieldOutpObject
  : GqlpModelBase
  , ItestRefPrntFieldOutpObject
{
  public decimal Parent { get; set; }

  public testRefPrntFieldOutpObject
    ( decimal pparent
    )
  {
    Parent = pparent;
  }
}
