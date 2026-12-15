//HintName: test_Schema_Intf.gen.cs
// Generated from {CurrentDirectory}Schema.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Schema;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Req<TT>
  : IGqlpInterfaceBase
{
  TT? AsT { get; }
  Itest_ReqObject<TT>? As__Req { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ReqObject<TT>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Opt<TT>
  : IGqlpInterfaceBase
{
  TT? AsT { get; }
  GqlpNull? AsNull { get; }
  Itest_OptObject<TT>? As__Opt { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_OptObject<TT>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_List<TT>
  : IGqlpInterfaceBase
{
  ICollection<TT>? AsT { get; }
  Itest_ListObject<TT>? As__List { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ListObject<TT>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Dict<TK,TT>
  : IGqlpInterfaceBase
{
  IDictionary<TK, TT>? AsT { get; }
  Itest_DictObject<TK,TT>? As__Dict { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_DictObject<TK,TT>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Map<TT>
  : IGqlpInterfaceBase
{
  IDictionary<string, TT>? AsT { get; }
  Itest_MapObject<TT>? As__Map { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_MapObject<TT>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Array<TT>
  : IGqlpInterfaceBase
{
  IDictionary<decimal, TT>? AsT { get; }
  Itest_ArrayObject<TT>? As__Array { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_ArrayObject<TT>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_IfElse<TT>
  : IGqlpInterfaceBase
{
  IDictionary<bool, TT>? AsT { get; }
  Itest_IfElseObject<TT>? As__IfElse { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_IfElseObject<TT>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Set<TK>
  : IGqlpInterfaceBase
{
  IDictionary<TK, GqlpUnit>? AsUnit { get; }
  Itest_SetObject<TK>? As__Set { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_SetObject<TK>
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_Mask<TK>
  : IGqlpInterfaceBase
{
  IDictionary<TK, bool>? AsBoolean { get; }
  Itest_MaskObject<TK>? As__Mask { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface Itest_MaskObject<TK>
  : IGqlpInterfaceBase
{
}

public interface Itest_Key
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface object
  : IGqlpInterfaceBase
{
  objectObject? As__Any { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface objectObject
  : IGqlpInterfaceBase
{
}
