//HintName: test_Union_Model.gen.cs
// Generated from {CurrentDirectory}Union.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Union;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_UnionRef
  : test_TypeRef<Itest_SimpleKind>
  , Itest_UnionRef
{
  public Itest_UnionRefObject? As__UnionRef { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_UnionRefObject
  : test_TypeRefObject<Itest_SimpleKind>
  , Itest_UnionRefObject
{

  public test_UnionRefObject
    ()
  {
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_UnionMember
  : test_UnionRef
  , Itest_UnionMember
{
  public Itest_UnionMemberObject? As__UnionMember { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_UnionMemberObject
  : test_UnionRefObject
  , Itest_UnionMemberObject
{
  public Itest_Name Union { get; set; }

  public test_UnionMemberObject
    ( Itest_Name punion
    )
  {
    Union = punion;
  }
}
