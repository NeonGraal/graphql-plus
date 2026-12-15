//HintName: test_constraint-parent-enum+Input_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-parent-enum+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_parent_enum_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstPrntEnumInp
  : IGqlpInterfaceBase
{
  ItestRefCnstPrntEnumInp<testParentCnstPrntEnumInp>? AsParentCnstPrntEnumInpparentCnstPrntEnumInp { get; }
  ItestCnstPrntEnumInpObject? As_CnstPrntEnumInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstPrntEnumInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstPrntEnumInp<TType>
  : IGqlpInterfaceBase
{
  ItestRefCnstPrntEnumInpObject<TType>? As_RefCnstPrntEnumInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstPrntEnumInpObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumCnstPrntEnumInp
{
  parentCnstPrntEnumInp = testParentCnstPrntEnumInp.parentCnstPrntEnumInp,
  cnstPrntEnumInp,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testParentCnstPrntEnumInp
{
  parentCnstPrntEnumInp,
}
