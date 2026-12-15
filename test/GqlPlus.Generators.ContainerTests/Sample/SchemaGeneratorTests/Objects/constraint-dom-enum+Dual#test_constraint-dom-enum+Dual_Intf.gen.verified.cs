//HintName: test_constraint-dom-enum+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-dom-enum+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_dom_enum_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstDomEnumDual
  : IGqlpInterfaceBase
{
  ItestRefCnstDomEnumDual<testEnumCnstDomEnumDual>? AsEnumCnstDomEnumDualcnstDomEnumDual { get; }
  ItestCnstDomEnumDualObject? As_CnstDomEnumDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstDomEnumDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefCnstDomEnumDual<TType>
  : IGqlpInterfaceBase
{
  ItestRefCnstDomEnumDualObject<TType>? As_RefCnstDomEnumDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefCnstDomEnumDualObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumCnstDomEnumDual
{
  cnstDomEnumDual,
  other,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestJustCnstDomEnumDual
  : IGqlpDomainEnum
{
  new testEnumCnstDomEnumDual? Value { get; }
}
