//HintName: test_constraint-field-obj+Input_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-field-obj+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_field_obj_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstFieldObjInp
  : ItestRefCnstFieldObjInp<ItestAltCnstFieldObjInp>
{
  ItestCnstFieldObjInpObject? As_CnstFieldObjInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstFieldObjInpObject
  : ItestRefCnstFieldObjInpObject<ItestAltCnstFieldObjInp>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefCnstFieldObjInp<TRef>
  : IGqlpInterfaceBase
{
  ItestRefCnstFieldObjInpObject<TRef>? As_RefCnstFieldObjInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefCnstFieldObjInpObject<TRef>
  : IGqlpInterfaceBase
{
  TRef Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntCnstFieldObjInp
  : IGqlpInterfaceBase
{
  string? AsString { get; }
  ItestPrntCnstFieldObjInpObject? As_PrntCnstFieldObjInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntCnstFieldObjInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltCnstFieldObjInp
  : ItestPrntCnstFieldObjInp
{
  ItestAltCnstFieldObjInpObject? As_AltCnstFieldObjInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestAltCnstFieldObjInpObject
  : ItestPrntCnstFieldObjInpObject
{
  decimal Alt { get; }
}
