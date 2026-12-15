//HintName: test_constraint-field-domain+Input_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-field-domain+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_field_domain_Input;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstFieldDmnInp
  : ItestRefCnstFieldDmnInp<ItestDomCnstFieldDmnInp>
{
  ItestCnstFieldDmnInpObject? As_CnstFieldDmnInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCnstFieldDmnInpObject
  : ItestRefCnstFieldDmnInpObject<ItestDomCnstFieldDmnInp>
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstFieldDmnInp<TRef>
  : IGqlpInterfaceBase
{
  ItestRefCnstFieldDmnInpObject<TRef>? As_RefCnstFieldDmnInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefCnstFieldDmnInpObject<TRef>
  : IGqlpInterfaceBase
{
  TRef Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDomCnstFieldDmnInp
  : IGqlpDomainString
{
}
