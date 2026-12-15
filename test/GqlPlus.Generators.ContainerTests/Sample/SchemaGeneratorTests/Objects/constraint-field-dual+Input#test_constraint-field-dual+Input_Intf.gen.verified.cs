//HintName: test_constraint-field-dual+Input_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-field-dual+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_field_dual_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstFieldDualInp
  : ItestRefCnstFieldDualInp<ItestAltCnstFieldDualInp>
{
  ItestCnstFieldDualInpObject? As_CnstFieldDualInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstFieldDualInpObject
  : ItestRefCnstFieldDualInpObject<ItestAltCnstFieldDualInp>
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstFieldDualInp<TRef>
  : IGqlpInterfaceBase
{
  ItestRefCnstFieldDualInpObject<TRef>? As_RefCnstFieldDualInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstFieldDualInpObject<TRef>
  : IGqlpInterfaceBase
{
  TRef Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntCnstFieldDualInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestPrntCnstFieldDualInpObject? As_PrntCnstFieldDualInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntCnstFieldDualInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltCnstFieldDualInp
  : ItestPrntCnstFieldDualInp
{
  ItestAltCnstFieldDualInpObject? As_AltCnstFieldDualInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltCnstFieldDualInpObject
  : ItestPrntCnstFieldDualInpObject
{
  decimal Alt { get; }
}
