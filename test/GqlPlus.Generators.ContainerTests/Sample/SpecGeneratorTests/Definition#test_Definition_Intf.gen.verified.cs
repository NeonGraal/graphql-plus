//HintName: test_Definition_Intf.gen.cs
// Generated from {CurrentDirectory}Definition.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Definition;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum bool
{
  false,
  true,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum GqlpNull
{
  null,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum GqlpUnit
{
  _,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum void
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface decimal
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface string
  : IGqlpDomainString
{
}

public interface Itest_Basic
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}

public interface Itest_Internal
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}

public interface Itest_Key
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Object
  : IGqlpInterfaceBase
{
  Itest_ObjectObject? As__Object { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ObjectObject
  : IGqlpInterfaceBase
{
}

public interface Itest_Domain
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Dual
  : IGqlpInterfaceBase
{
  Itest_DualObject? As__Dual { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DualObject
  : IGqlpInterfaceBase
{
}

public interface Itest_Enum
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Input
  : IGqlpInterfaceBase
{
  Itest_InputObject? As__Input { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_InputObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Output
  : IGqlpInterfaceBase
{
  Itest_OutputObject? As__Output { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OutputObject
  : IGqlpInterfaceBase
{
}

public interface Itest_Union
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}

public interface Itest_Simple
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}
