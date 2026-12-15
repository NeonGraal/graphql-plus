//HintName: test_constraint-parent-enum+Input_Model.gen.cs
// Generated from {CurrentDirectory}constraint-parent-enum+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_parent_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstPrntEnumInp
  : GqlpModelBase
  , ItestCnstPrntEnumInp
{
  public ItestRefCnstPrntEnumInp<testParentCnstPrntEnumInp>? AsParentCnstPrntEnumInpparentCnstPrntEnumInp { get; set; }
  public ItestCnstPrntEnumInpObject? As_CnstPrntEnumInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testCnstPrntEnumInpObject
  : GqlpModelBase
  , ItestCnstPrntEnumInpObject
{

  public testCnstPrntEnumInpObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstPrntEnumInp<TType>
  : GqlpModelBase
  , ItestRefCnstPrntEnumInp<TType>
{
  public ItestRefCnstPrntEnumInpObject<TType>? As_RefCnstPrntEnumInp { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testRefCnstPrntEnumInpObject<TType>
  : GqlpModelBase
  , ItestRefCnstPrntEnumInpObject<TType>
{
  public TType Field { get; set; }

  public testRefCnstPrntEnumInpObject
    ( TType pfield
    )
  {
    Field = pfield;
  }
}
