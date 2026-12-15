//HintName: test_default_Model.gen.cs
// Generated from {CurrentDirectory}default.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_default;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testQuery
  : GqlpModelBase
  , ItestQuery
{
  public ItestQueryObject? As_Query { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testQueryObject
  : GqlpModelBase
  , ItestQueryObject
{

  public testQueryObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testMutation
  : GqlpModelBase
  , ItestMutation
{
  public ItestMutationObject? As_Mutation { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testMutationObject
  : GqlpModelBase
  , ItestMutationObject
{

  public testMutationObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testSubscription
  : GqlpModelBase
  , ItestSubscription
{
  public ItestSubscriptionObject? As_Subscription { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class testSubscriptionObject
  : GqlpModelBase
  , ItestSubscriptionObject
{

  public testSubscriptionObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Schema
  : GqlpModelBase
  , Itest_Schema
{
  public Itest_SchemaObject? As__Schema { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_SchemaObject
  : GqlpModelBase
  , Itest_SchemaObject
{

  public test_SchemaObject
    ()
  {
  }
}
