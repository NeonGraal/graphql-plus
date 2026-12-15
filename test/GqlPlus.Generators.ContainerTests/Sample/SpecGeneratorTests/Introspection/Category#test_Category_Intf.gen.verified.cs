//HintName: test_Category_Intf.gen.cs
// Generated from {CurrentDirectory}Category.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Category;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Categories
  : Itest_AndType
{
  Itest_Category? As_Category { get; }
  Itest_CategoriesObject? As__Categories { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_CategoriesObject
  : Itest_AndTypeObject
{
  Itest_Category Category { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Category
  : Itest_Aliased
{
  Itest_CategoryObject? As__Category { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_CategoryObject
  : Itest_AliasedObject
{
  test_Resolution Resolution { get; }
  Itest_TypeRef<Itest_TypeKind> Output { get; }
  ICollection<Itest_Modifiers> Modifiers { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum test_Resolution
{
  Parallel,
  Sequential,
  Single,
}
