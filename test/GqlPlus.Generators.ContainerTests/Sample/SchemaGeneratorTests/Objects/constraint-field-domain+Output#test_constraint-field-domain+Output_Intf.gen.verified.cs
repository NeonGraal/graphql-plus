//HintName: test_constraint-field-domain+Output_Intf.gen.cs
// Generated from {CurrentDirectory}constraint-field-domain+Output.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_constraint_field_domain_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstFieldDmnOutp
  : ItestRefCnstFieldDmnOutp<ItestDomCnstFieldDmnOutp>
{
  ItestCnstFieldDmnOutpObject? As_CnstFieldDmnOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestCnstFieldDmnOutpObject
  : ItestRefCnstFieldDmnOutpObject<ItestDomCnstFieldDmnOutp>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefCnstFieldDmnOutp<TRef>
  : IGqlpInterfaceBase
{
  ItestRefCnstFieldDmnOutpObject<TRef>? As_RefCnstFieldDmnOutp { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRefCnstFieldDmnOutpObject<TRef>
  : IGqlpInterfaceBase
{
  TRef Field { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDomCnstFieldDmnOutp
  : IGqlpDomainString
{
}
