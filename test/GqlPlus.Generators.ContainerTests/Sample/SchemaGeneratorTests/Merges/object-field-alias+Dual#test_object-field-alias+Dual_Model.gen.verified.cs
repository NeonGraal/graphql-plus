//HintName: test_object-field-alias+Dual_Model.gen.cs
// Generated from {CurrentDirectory}object-field-alias+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_alias_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjFieldAliasDual
  : GqlpModelBase
  , ItestObjFieldAliasDual
{
  public ItestObjFieldAliasDualObject? As_ObjFieldAliasDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testObjFieldAliasDualObject
  : GqlpModelBase
  , ItestObjFieldAliasDualObject
{
  public ItestFldObjFieldAliasDual Field { get; set; }

  public testObjFieldAliasDualObject
    ( ItestFldObjFieldAliasDual pfield
    )
  {
    Field = pfield;
  }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFldObjFieldAliasDual
  : GqlpModelBase
  , ItestFldObjFieldAliasDual
{
  public ItestFldObjFieldAliasDualObject? As_FldObjFieldAliasDual { get; set; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public class testFldObjFieldAliasDualObject
  : GqlpModelBase
  , ItestFldObjFieldAliasDualObject
{

  public testFldObjFieldAliasDualObject
    ()
  {
  }
}
