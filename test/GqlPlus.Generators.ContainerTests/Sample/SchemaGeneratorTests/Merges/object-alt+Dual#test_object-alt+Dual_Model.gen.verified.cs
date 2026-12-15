//HintName: test_object-alt+Dual_Model.gen.cs
// Generated from {CurrentDirectory}object-alt+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjAltDual
  : GqlpModelBase
  , ItestObjAltDual
{
  public ItestObjAltDualType? AsObjAltDualType { get; set; }
  public ItestObjAltDualObject? As_ObjAltDual { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjAltDualObject
  : GqlpModelBase
  , ItestObjAltDualObject
{

  public testObjAltDualObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjAltDualType
  : GqlpModelBase
  , ItestObjAltDualType
{
  public ItestObjAltDualTypeObject? As_ObjAltDualType { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjAltDualTypeObject
  : GqlpModelBase
  , ItestObjAltDualTypeObject
{

  public testObjAltDualTypeObject
    ()
  {
  }
}
