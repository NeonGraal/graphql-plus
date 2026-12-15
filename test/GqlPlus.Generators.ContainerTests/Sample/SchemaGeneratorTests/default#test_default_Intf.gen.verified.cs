//HintName: test_default_Intf.gen.cs
// Generated from {CurrentDirectory}default.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_default;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestQuery
  : IGqlpInterfaceBase
{
  ItestQueryObject? As_Query { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestQueryObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestMutation
  : IGqlpInterfaceBase
{
  ItestMutationObject? As_Mutation { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestMutationObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestSubscription
  : IGqlpInterfaceBase
{
  ItestSubscriptionObject? As_Subscription { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestSubscriptionObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface Itest_Schema
  : IGqlpInterfaceBase
{
  Itest_SchemaObject? As__Schema { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface Itest_SchemaObject
  : IGqlpInterfaceBase
{
}
