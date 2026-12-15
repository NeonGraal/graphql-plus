//HintName: test_Option_Intf.gen.cs
// Generated from {CurrentDirectory}Option.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Option;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Setting
  : Itest_Named
{
  Itest_SettingObject? As__Setting { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_SettingObject
  : Itest_NamedObject
{
  GqlpValue Value { get; }
}
