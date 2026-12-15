//HintName: test_constraint-dom-enum+Output_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-dom-enum+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_dom_enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstDomEnumOutp
  : IGqlpInterfaceBase
{
  ItestRefCnstDomEnumOutp<testEnumCnstDomEnumOutp>? AsEnumCnstDomEnumOutpcnstDomEnumOutp { get; }
  ItestCnstDomEnumOutpObject? As_CnstDomEnumOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstDomEnumOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefCnstDomEnumOutp<TType>
  : IGqlpInterfaceBase
{
  ItestRefCnstDomEnumOutpObject<TType>? As_RefCnstDomEnumOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefCnstDomEnumOutpObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumCnstDomEnumOutp
{
  cnstDomEnumOutp,
  other,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestJustCnstDomEnumOutp
  : IGqlpDomainEnum
{
  new testEnumCnstDomEnumOutp? Value { get; }
}
