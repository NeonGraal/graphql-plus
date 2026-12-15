//HintName: test_constraint-enum+Output_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-enum+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_enum_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstEnumOutp
  : IGqlpInterfaceBase
{
  ItestRefCnstEnumOutp<testEnumCnstEnumOutp>? AsEnumCnstEnumOutpcnstEnumOutp { get; }
  ItestCnstEnumOutpObject? As_CnstEnumOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstEnumOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstEnumOutp<TType>
  : IGqlpInterfaceBase
{
  ItestRefCnstEnumOutpObject<TType>? As_RefCnstEnumOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstEnumOutpObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumCnstEnumOutp
{
  cnstEnumOutp,
}
