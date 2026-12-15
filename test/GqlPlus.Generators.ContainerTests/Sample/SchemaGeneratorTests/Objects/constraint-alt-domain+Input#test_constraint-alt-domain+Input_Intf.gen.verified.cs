//HintName: test_constraint-alt-domain+Input_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-alt-domain+Input.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_alt_domain_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstAltDmnInp
  : IGqlpInterfaceBase
{
  ItestRefCnstAltDmnInp<ItestDomCnstAltDmnInp>? AsRefCnstAltDmnInp { get; }
  ItestCnstAltDmnInpObject? As_CnstAltDmnInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstAltDmnInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefCnstAltDmnInp<TRef>
  : IGqlpInterfaceBase
{
  TRef? Asref { get; }
  ItestRefCnstAltDmnInpObject<TRef>? As_RefCnstAltDmnInp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefCnstAltDmnInpObject<TRef>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDomCnstAltDmnInp
  : IGqlpDomainString
{
}
