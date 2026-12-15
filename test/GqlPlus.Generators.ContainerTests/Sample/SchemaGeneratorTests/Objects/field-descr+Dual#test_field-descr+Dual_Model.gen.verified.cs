//HintName: test_field-descr+Dual_Model.gen.cs
// Generated from {CurrentDirectory}field-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_descr_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFieldDescrDual
  : GqlpModelBase
  , ItestFieldDescrDual
{
  public ItestFieldDescrDualObject? As_FieldDescrDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFieldDescrDualObject
  : GqlpModelBase
  , ItestFieldDescrDualObject
{
  public string Field { get; set; }

  public testFieldDescrDualObject
    ( string pfield
    )
  {
    Field = pfield;
  }
}
