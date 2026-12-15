//HintName: test_generic-descr+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-descr+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_descr_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcDescrDual<TType>
  : GqlpModelBase
  , ItestGnrcDescrDual<TType>
{
  public ItestGnrcDescrDualObject<TType>? As_GnrcDescrDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcDescrDualObject<TType>
  : GqlpModelBase
  , ItestGnrcDescrDualObject<TType>
{
  public TType Field { get; set; }

  public testGnrcDescrDualObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}
