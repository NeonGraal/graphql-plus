//HintName: test_object-constraint+Dual_Model.gen.cs
// Generated from {CurrentDirectory}object-constraint+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_constraint_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjCnstDual<TType>
  : GqlpModelBase
  , ItestObjCnstDual<TType>
{
  public ItestObjCnstDualObject<TType>? As_ObjCnstDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjCnstDualObject<TType>
  : GqlpModelBase
  , ItestObjCnstDualObject<TType>
{
  public TType Field { get; set; }
  public TType Str { get; set; }

  public testObjCnstDualObject
    ( TType pfield
    , TType pstr
    )
  {
    Field = pfield;
    Str = pstr;
  }
}
