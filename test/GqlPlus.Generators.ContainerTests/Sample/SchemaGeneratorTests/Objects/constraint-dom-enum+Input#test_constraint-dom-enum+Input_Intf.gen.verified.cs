//HintName: test_constraint-dom-enum+Input_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-dom-enum+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_dom_enum_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstDomEnumInp
  : IGqlpInterfaceBase
{
  ItestRefCnstDomEnumInp<testEnumCnstDomEnumInp>? AsEnumCnstDomEnumInpcnstDomEnumInp { get; }
  ItestCnstDomEnumInpObject? As_CnstDomEnumInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstDomEnumInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefCnstDomEnumInp<TType>
  : IGqlpInterfaceBase
{
  ItestRefCnstDomEnumInpObject<TType>? As_RefCnstDomEnumInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefCnstDomEnumInpObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumCnstDomEnumInp
{
  cnstDomEnumInp,
  other,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestJustCnstDomEnumInp
  : IGqlpDomainEnum
{
  new testEnumCnstDomEnumInp? Value { get; }
}
