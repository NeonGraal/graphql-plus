//HintName: test_object-field+Dual_Model.gen.cs
// Generated from {CurrentDirectory}object-field+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjFieldDual
  : GqlpModelBase
  , ItestObjFieldDual
{
  public ItestObjFieldDualObject? As_ObjFieldDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjFieldDualObject
  : GqlpModelBase
  , ItestObjFieldDualObject
{
  public ItestFldObjFieldDual Field { get; set; }

  public testObjFieldDualObject
    ( ItestFldObjFieldDual pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFldObjFieldDual
  : GqlpModelBase
  , ItestFldObjFieldDual
{
  public ItestFldObjFieldDualObject? As_FldObjFieldDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFldObjFieldDualObject
  : GqlpModelBase
  , ItestFldObjFieldDualObject
{

  public testFldObjFieldDualObject
    ()
  {
  }
}
