//HintName: test_Names_Intf.gen.cs
// Generated from {CurrentDirectory}Names.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Names;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Aliased
  : Itest_Named
{
  Itest_AliasedObject? As__Aliased { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_AliasedObject
  : Itest_NamedObject
{
  ICollection<Itest_Name> Aliases { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Named
  : Itest_Described
{
  Itest_NamedObject? As__Named { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_NamedObject
  : Itest_DescribedObject
{
  Itest_Name Name { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Described
  : IGqlpInterfaceBase
{
  Itest_DescribedObject? As__Described { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DescribedObject
  : IGqlpInterfaceBase
{
  ICollection<string> Description { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_AndType
  : Itest_Named
{
  Itest_Type? As_Type { get; }
  Itest_AndTypeObject? As__AndType { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_AndTypeObject
  : Itest_NamedObject
{
  Itest_Type Type { get; }
}
