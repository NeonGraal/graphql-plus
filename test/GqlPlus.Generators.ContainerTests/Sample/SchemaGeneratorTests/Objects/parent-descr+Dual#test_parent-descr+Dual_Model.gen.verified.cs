//HintName: test_parent-descr+Dual_Model.gen.cs
// Generated from {CurrentDirectory}parent-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_parent_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntDescrDual
  : testRefPrntDescrDual
  , ItestPrntDescrDual
{
  public ItestPrntDescrDualObject? As_PrntDescrDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testPrntDescrDualObject
  : testRefPrntDescrDualObject
  , ItestPrntDescrDualObject
{

  public testPrntDescrDualObject
    ( decimal pparent
    ) : base(pparent)
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntDescrDual
  : GqlpModelBase
  , ItestRefPrntDescrDual
{
  public string? AsString { get; set; }
  public ItestRefPrntDescrDualObject? As_RefPrntDescrDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefPrntDescrDualObject
  : GqlpModelBase
  , ItestRefPrntDescrDualObject
{
  public decimal Parent { get; set; }

  public testRefPrntDescrDualObject
    ( decimal pparent
    )
  {
    Parent = pparent;
  }
}
