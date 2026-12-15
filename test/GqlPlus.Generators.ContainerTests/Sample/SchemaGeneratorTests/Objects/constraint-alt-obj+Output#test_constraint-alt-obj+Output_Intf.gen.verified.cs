//HintName: test_constraint-alt-obj+Output_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-alt-obj+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_obj_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstAltObjOutp
  : IGqlpInterfaceBase
{
  ItestRefCnstAltObjOutp<ItestAltCnstAltObjOutp>? AsRefCnstAltObjOutp { get; }
  ItestCnstAltObjOutpObject? As_CnstAltObjOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstAltObjOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstAltObjOutp<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefCnstAltObjOutpObject<TRef>? As_RefCnstAltObjOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstAltObjOutpObject<TRef>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntCnstAltObjOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestPrntCnstAltObjOutpObject? As_PrntCnstAltObjOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntCnstAltObjOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltCnstAltObjOutp
  : ItestPrntCnstAltObjOutp
{
  ItestAltCnstAltObjOutpObject? As_AltCnstAltObjOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltCnstAltObjOutpObject
  : ItestPrntCnstAltObjOutpObject
{
  decimal Alt { get; }
}
