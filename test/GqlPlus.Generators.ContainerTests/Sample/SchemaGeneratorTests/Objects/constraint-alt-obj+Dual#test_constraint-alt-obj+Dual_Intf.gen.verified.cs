//HintName: test_constraint-alt-obj+Dual_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-alt-obj+Dual.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_obj_Dual;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstAltObjDual
  : IGqlpInterfaceBase
{
  ItestRefCnstAltObjDual<ItestAltCnstAltObjDual>? AsRefCnstAltObjDual { get; }
  ItestCnstAltObjDualObject? As_CnstAltObjDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstAltObjDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstAltObjDual<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefCnstAltObjDualObject<TRef>? As_RefCnstAltObjDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstAltObjDualObject<TRef>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntCnstAltObjDual
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestPrntCnstAltObjDualObject? As_PrntCnstAltObjDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntCnstAltObjDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltCnstAltObjDual
  : ItestPrntCnstAltObjDual
{
  ItestAltCnstAltObjDualObject? As_AltCnstAltObjDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltCnstAltObjDualObject
  : ItestPrntCnstAltObjDualObject
{
  decimal Alt { get; }
}
