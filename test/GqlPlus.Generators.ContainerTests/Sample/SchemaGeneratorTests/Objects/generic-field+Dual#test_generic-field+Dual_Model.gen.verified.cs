//HintName: test_generic-field+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-field+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldDual<TType>
  : GqlpModelBase
  , ItestGnrcFieldDual<TType>
{
  public ItestGnrcFieldDualObject<TType>? As_GnrcFieldDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldDualObject<TType>
  : GqlpModelBase
  , ItestGnrcFieldDualObject<TType>
{
  public TType Field { get; set; }

  public testGnrcFieldDualObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}
