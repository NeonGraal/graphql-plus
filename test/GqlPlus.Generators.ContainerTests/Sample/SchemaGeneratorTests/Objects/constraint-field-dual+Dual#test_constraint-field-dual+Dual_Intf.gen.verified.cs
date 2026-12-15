//HintName: test_constraint-field-dual+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-field-dual+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_field_dual_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstFieldDualDual
  : ItestRefCnstFieldDualDual<ItestAltCnstFieldDualDual>
{
  ItestCnstFieldDualDualObject? As_CnstFieldDualDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstFieldDualDualObject
  : ItestRefCnstFieldDualDualObject<ItestAltCnstFieldDualDual>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefCnstFieldDualDual<TRef>
  : IGqlpInterfaceBase
{
  ItestRefCnstFieldDualDualObject<TRef>? As_RefCnstFieldDualDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefCnstFieldDualDualObject<TRef>
  : IGqlpInterfaceBase
{
  TRef Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntCnstFieldDualDual
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestPrntCnstFieldDualDualObject? As_PrntCnstFieldDualDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntCnstFieldDualDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltCnstFieldDualDual
  : ItestPrntCnstFieldDualDual
{
  ItestAltCnstFieldDualDualObject? As_AltCnstFieldDualDual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltCnstFieldDualDualObject
  : ItestPrntCnstFieldDualDualObject
{
  decimal Alt { get; }
}
