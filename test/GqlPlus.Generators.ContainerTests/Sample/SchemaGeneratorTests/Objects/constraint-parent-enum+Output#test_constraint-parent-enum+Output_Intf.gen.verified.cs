//HintName: test_constraint-parent-enum+Output_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-parent-enum+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_parent_enum_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstPrntEnumOutp
  : IGqlpInterfaceBase
{
  ItestRefCnstPrntEnumOutp<testParentCnstPrntEnumOutp>? AsParentCnstPrntEnumOutpparentCnstPrntEnumOutp { get; }
  ItestCnstPrntEnumOutpObject? As_CnstPrntEnumOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstPrntEnumOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstPrntEnumOutp<TType>
  : IGqlpInterfaceBase
{
  ItestRefCnstPrntEnumOutpObject<TType>? As_RefCnstPrntEnumOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstPrntEnumOutpObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumCnstPrntEnumOutp
{
  parentCnstPrntEnumOutp = testParentCnstPrntEnumOutp.parentCnstPrntEnumOutp,
  cnstPrntEnumOutp,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testParentCnstPrntEnumOutp
{
  parentCnstPrntEnumOutp,
}
