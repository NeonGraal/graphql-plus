//HintName: test_object-constraint+Output_Model.gen.cs
// Generated from {CurrentDirectory}object-constraint+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_constraint_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjCnstOutp<TType>
  : GqlpModelBase
  , ItestObjCnstOutp<TType>
{
  public ItestObjCnstOutpObject<TType>? As_ObjCnstOutp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testObjCnstOutpObject<TType>
  : GqlpModelBase
  , ItestObjCnstOutpObject<TType>
{
  public TType Field { get; set; }
  public TType Str { get; set; }

  public testObjCnstOutpObject
    ( TType pfield
    , TType pstr
    )
  {
    Field = pfield;
    Str = pstr;
  }
}
