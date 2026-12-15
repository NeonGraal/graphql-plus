//HintName: test_constraint-field-obj+Output_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-field-obj+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_field_obj_Output;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstFieldObjOutp
  : ItestRefCnstFieldObjOutp<ItestAltCnstFieldObjOutp>
{
  ItestCnstFieldObjOutpObject? As_CnstFieldObjOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstFieldObjOutpObject
  : ItestRefCnstFieldObjOutpObject<ItestAltCnstFieldObjOutp>
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstFieldObjOutp<TRef>
  : IGqlpInterfaceBase
{
  ItestRefCnstFieldObjOutpObject<TRef>? As_RefCnstFieldObjOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstFieldObjOutpObject<TRef>
  : IGqlpInterfaceBase
{
  TRef Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntCnstFieldObjOutp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestPrntCnstFieldObjOutpObject? As_PrntCnstFieldObjOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntCnstFieldObjOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltCnstFieldObjOutp
  : ItestPrntCnstFieldObjOutp
{
  ItestAltCnstFieldObjOutpObject? As_AltCnstFieldObjOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestAltCnstFieldObjOutpObject
  : ItestPrntCnstFieldObjOutpObject
{
  decimal Alt { get; }
}
