//HintName: test_generic-field-arg+Dual_Model.gen.cs
// Generated from {CurrentDirectory}generic-field-arg+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_arg_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldArgDual<TType>
  : GqlpModelBase
  , ItestGnrcFieldArgDual<TType>
{
  public ItestGnrcFieldArgDualObject<TType>? As_GnrcFieldArgDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testGnrcFieldArgDualObject<TType>
  : GqlpModelBase
  , ItestGnrcFieldArgDualObject<TType>
{
  public ItestRefGnrcFieldArgDual<TType> Field { get; set; }

  public testGnrcFieldArgDualObject
    ( ItestRefGnrcFieldArgDual<TType> pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcFieldArgDual<TRef>
  : GqlpModelBase
  , ItestRefGnrcFieldArgDual<TRef>
{
  public TRef? Asref { get; set; }
  public ItestRefGnrcFieldArgDualObject<TRef>? As_RefGnrcFieldArgDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefGnrcFieldArgDualObject<TRef>
  : GqlpModelBase
  , ItestRefGnrcFieldArgDualObject<TRef>
{

  public testRefGnrcFieldArgDualObject
    ()
  {
  }
}
