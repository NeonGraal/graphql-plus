//HintName: test_+Merges_Intf.gen.cs
// Generated from {CurrentDirectory}+Merges.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp__Merges;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCtgr
  : IGqlpInterfaceBase
{
  ItestCtgrObject? As_Ctgr { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCtgrObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCtgrAlias
  : IGqlpInterfaceBase
{
  ItestCtgrAliasObject? As_CtgrAlias { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCtgrAliasObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCtgrDescr
  : IGqlpInterfaceBase
{
  ItestCtgrDescrObject? As_CtgrDescr { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCtgrDescrObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCtgrMod
  : IGqlpInterfaceBase
{
  ItestCtgrModObject? As_CtgrMod { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestCtgrModObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestInDrctParam
  : IGqlpInterfaceBase
{
  ItestInDrctParamObject? As_InDrctParam { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestInDrctParamObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnAlias
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnBool
  : IGqlpDomainBoolean
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnBoolDiff
  : IGqlpDomainBoolean
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnBoolSame
  : IGqlpDomainBoolean
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumDiff
  : IGqlpDomainEnum
{
  new bool? Value { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumSame
  : IGqlpDomainEnum
{
  new bool? Value { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnNmbr
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnNmbrDiff
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnNmbrSame
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnStr
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnStrDiff
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnStrSame
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumAlias
{
  enumAlias,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDiff
{
  one,
  two,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumSame
{
  enumSame,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumSamePrnt
{
  prnt_enumSamePrnt = testPrntEnumSamePrnt.prnt_enumSamePrnt,
  enumSamePrnt,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testPrntEnumSamePrnt
{
  prnt_enumSamePrnt,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumValueAlias
{
  enumValueAlias,
  val1 = enumValueAlias,
  val2 = enumValueAlias,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjDual
  : IGqlpInterfaceBase
{
  ItestObjDualObject? As_ObjDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjInp
  : IGqlpInterfaceBase
{
  ItestObjInpObject? As_ObjInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjOutp
  : IGqlpInterfaceBase
{
  ItestObjOutpObject? As_ObjOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAliasDual
  : IGqlpInterfaceBase
{
  ItestObjAliasDualObject? As_ObjAliasDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAliasDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAliasInp
  : IGqlpInterfaceBase
{
  ItestObjAliasInpObject? As_ObjAliasInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAliasInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAliasOutp
  : IGqlpInterfaceBase
{
  ItestObjAliasOutpObject? As_ObjAliasOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAliasOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltDual
  : IGqlpInterfaceBase
{
  ItestObjAltDualType? AsObjAltDualType { get; }
  ItestObjAltDualObject? As_ObjAltDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltDualType
  : IGqlpInterfaceBase
{
  ItestObjAltDualTypeObject? As_ObjAltDualType { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltDualTypeObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltInp
  : IGqlpInterfaceBase
{
  ItestObjAltInpType? AsObjAltInpType { get; }
  ItestObjAltInpObject? As_ObjAltInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltInpType
  : IGqlpInterfaceBase
{
  ItestObjAltInpTypeObject? As_ObjAltInpType { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltInpTypeObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltOutp
  : IGqlpInterfaceBase
{
  ItestObjAltOutpType? AsObjAltOutpType { get; }
  ItestObjAltOutpObject? As_ObjAltOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltOutpType
  : IGqlpInterfaceBase
{
  ItestObjAltOutpTypeObject? As_ObjAltOutpType { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltOutpTypeObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltEnumDual
  : IGqlpInterfaceBase
{
  bool? AsBooleantrue { get; }
  bool? AsBooleanfalse { get; }
  ItestObjAltEnumDualObject? As_ObjAltEnumDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltEnumDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltEnumInp
  : IGqlpInterfaceBase
{
  bool? AsBooleantrue { get; }
  bool? AsBooleanfalse { get; }
  ItestObjAltEnumInpObject? As_ObjAltEnumInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltEnumInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltEnumOutp
  : IGqlpInterfaceBase
{
  bool? AsBooleantrue { get; }
  bool? AsBooleanfalse { get; }
  ItestObjAltEnumOutpObject? As_ObjAltEnumOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjAltEnumOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjCnstDual<TType>
  : IGqlpInterfaceBase
{
  ItestObjCnstDualObject<TType>? As_ObjCnstDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjCnstDualObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
  TType Str { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjCnstInp<TType>
  : IGqlpInterfaceBase
{
  ItestObjCnstInpObject<TType>? As_ObjCnstInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjCnstInpObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
  TType Str { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjCnstOutp<TType>
  : IGqlpInterfaceBase
{
  ItestObjCnstOutpObject<TType>? As_ObjCnstOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjCnstOutpObject<TType>
  : IGqlpInterfaceBase
{
  TType Field { get; }
  TType Str { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldDual
  : IGqlpInterfaceBase
{
  ItestObjFieldDualObject? As_ObjFieldDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldDualObject
  : IGqlpInterfaceBase
{
  ItestFldObjFieldDual Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldObjFieldDual
  : IGqlpInterfaceBase
{
  ItestFldObjFieldDualObject? As_FldObjFieldDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldObjFieldDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldInp
  : IGqlpInterfaceBase
{
  ItestObjFieldInpObject? As_ObjFieldInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldInpObject
  : IGqlpInterfaceBase
{
  ItestFldObjFieldInp Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldObjFieldInp
  : IGqlpInterfaceBase
{
  ItestFldObjFieldInpObject? As_FldObjFieldInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldObjFieldInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldOutp
  : IGqlpInterfaceBase
{
  ItestObjFieldOutpObject? As_ObjFieldOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldOutpObject
  : IGqlpInterfaceBase
{
  ItestFldObjFieldOutp Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldObjFieldOutp
  : IGqlpInterfaceBase
{
  ItestFldObjFieldOutpObject? As_FldObjFieldOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldObjFieldOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldAliasDual
  : IGqlpInterfaceBase
{
  ItestObjFieldAliasDualObject? As_ObjFieldAliasDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldAliasDualObject
  : IGqlpInterfaceBase
{
  ItestFldObjFieldAliasDual Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldObjFieldAliasDual
  : IGqlpInterfaceBase
{
  ItestFldObjFieldAliasDualObject? As_FldObjFieldAliasDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldObjFieldAliasDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldAliasInp
  : IGqlpInterfaceBase
{
  ItestObjFieldAliasInpObject? As_ObjFieldAliasInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldAliasInpObject
  : IGqlpInterfaceBase
{
  ItestFldObjFieldAliasInp Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldObjFieldAliasInp
  : IGqlpInterfaceBase
{
  ItestFldObjFieldAliasInpObject? As_FldObjFieldAliasInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldObjFieldAliasInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldAliasOutp
  : IGqlpInterfaceBase
{
  ItestObjFieldAliasOutpObject? As_ObjFieldAliasOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldAliasOutpObject
  : IGqlpInterfaceBase
{
  ItestFldObjFieldAliasOutp Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldObjFieldAliasOutp
  : IGqlpInterfaceBase
{
  ItestFldObjFieldAliasOutpObject? As_FldObjFieldAliasOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldObjFieldAliasOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldEnumAliasDual
  : IGqlpInterfaceBase
{
  ItestObjFieldEnumAliasDualObject? As_ObjFieldEnumAliasDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldEnumAliasDualObject
  : IGqlpInterfaceBase
{
  bool Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldEnumAliasInp
  : IGqlpInterfaceBase
{
  ItestObjFieldEnumAliasInpObject? As_ObjFieldEnumAliasInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldEnumAliasInpObject
  : IGqlpInterfaceBase
{
  bool Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldEnumAliasOutp
  : IGqlpInterfaceBase
{
  ItestObjFieldEnumAliasOutpObject? As_ObjFieldEnumAliasOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldEnumAliasOutpObject
  : IGqlpInterfaceBase
{
  bool Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldEnumValueDual
  : IGqlpInterfaceBase
{
  ItestObjFieldEnumValueDualObject? As_ObjFieldEnumValueDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldEnumValueDualObject
  : IGqlpInterfaceBase
{
  bool Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldEnumValueInp
  : IGqlpInterfaceBase
{
  ItestObjFieldEnumValueInpObject? As_ObjFieldEnumValueInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldEnumValueInpObject
  : IGqlpInterfaceBase
{
  bool Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldEnumValueOutp
  : IGqlpInterfaceBase
{
  ItestObjFieldEnumValueOutpObject? As_ObjFieldEnumValueOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldEnumValueOutpObject
  : IGqlpInterfaceBase
{
  bool Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldTypeAliasDual
  : IGqlpInterfaceBase
{
  ItestObjFieldTypeAliasDualObject? As_ObjFieldTypeAliasDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldTypeAliasDualObject
  : IGqlpInterfaceBase
{
  string Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldTypeAliasInp
  : IGqlpInterfaceBase
{
  ItestObjFieldTypeAliasInpObject? As_ObjFieldTypeAliasInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldTypeAliasInpObject
  : IGqlpInterfaceBase
{
  string Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldTypeAliasOutp
  : IGqlpInterfaceBase
{
  ItestObjFieldTypeAliasOutpObject? As_ObjFieldTypeAliasOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjFieldTypeAliasOutpObject
  : IGqlpInterfaceBase
{
  string Field { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjParamDual<TTest,TType>
  : IGqlpInterfaceBase
{
  ItestObjParamDualObject<TTest,TType>? As_ObjParamDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjParamDualObject<TTest,TType>
  : IGqlpInterfaceBase
{
  TTest Test { get; }
  TType Type { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjParamInp<TTest,TType>
  : IGqlpInterfaceBase
{
  ItestObjParamInpObject<TTest,TType>? As_ObjParamInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjParamInpObject<TTest,TType>
  : IGqlpInterfaceBase
{
  TTest Test { get; }
  TType Type { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjParamOutp<TTest,TType>
  : IGqlpInterfaceBase
{
  ItestObjParamOutpObject<TTest,TType>? As_ObjParamOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjParamOutpObject<TTest,TType>
  : IGqlpInterfaceBase
{
  TTest Test { get; }
  TType Type { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjParamDupDual<TTest>
  : IGqlpInterfaceBase
{
  ItestObjParamDupDualObject<TTest>? As_ObjParamDupDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjParamDupDualObject<TTest>
  : IGqlpInterfaceBase
{
  TTest Test { get; }
  TTest Type { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjParamDupInp<TTest>
  : IGqlpInterfaceBase
{
  ItestObjParamDupInpObject<TTest>? As_ObjParamDupInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjParamDupInpObject<TTest>
  : IGqlpInterfaceBase
{
  TTest Test { get; }
  TTest Type { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjParamDupOutp<TTest>
  : IGqlpInterfaceBase
{
  ItestObjParamDupOutpObject<TTest>? As_ObjParamDupOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjParamDupOutpObject<TTest>
  : IGqlpInterfaceBase
{
  TTest Test { get; }
  TTest Type { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjPrntDual
  : ItestRefObjPrntDual
{
  ItestObjPrntDualObject? As_ObjPrntDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjPrntDualObject
  : ItestRefObjPrntDualObject
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefObjPrntDual
  : IGqlpInterfaceBase
{
  ItestRefObjPrntDualObject? As_RefObjPrntDual { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefObjPrntDualObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjPrntInp
  : ItestRefObjPrntInp
{
  ItestObjPrntInpObject? As_ObjPrntInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjPrntInpObject
  : ItestRefObjPrntInpObject
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefObjPrntInp
  : IGqlpInterfaceBase
{
  ItestRefObjPrntInpObject? As_RefObjPrntInp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefObjPrntInpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjPrntOutp
  : ItestRefObjPrntOutp
{
  ItestObjPrntOutpObject? As_ObjPrntOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestObjPrntOutpObject
  : ItestRefObjPrntOutpObject
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefObjPrntOutp
  : IGqlpInterfaceBase
{
  ItestRefObjPrntOutpObject? As_RefObjPrntOutp { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRefObjPrntOutpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestOp
  : IGqlpInterfaceBase
{
  ItestOpObject? As_Op { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestOpObject
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestOutpFieldParam
  : IGqlpInterfaceBase
{
  ItestOutpFieldParamObject? As_OutpFieldParam { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestOutpFieldParamObject
  : IGqlpInterfaceBase
{
  ItestFldOutpFieldParam? Field(ItestOutpFieldParam1 parameter);
  ItestFldOutpFieldParam? Field();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestOutpFieldParam1
  : IGqlpInterfaceBase
{
  ItestOutpFieldParam1Object? As_OutpFieldParam1 { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestOutpFieldParam1Object
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestOutpFieldParam2
  : IGqlpInterfaceBase
{
  ItestOutpFieldParam2Object? As_OutpFieldParam2 { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestOutpFieldParam2Object
  : IGqlpInterfaceBase
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldOutpFieldParam
  : IGqlpInterfaceBase
{
  ItestFldOutpFieldParamObject? As_FldOutpFieldParam { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestFldOutpFieldParamObject
  : IGqlpInterfaceBase
{
}

public interface ItestUnionAlias
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}

public interface ItestUnionDiff
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}

public interface ItestUnionSame
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}

public interface ItestUnionSamePrnt
  : ItestPrntUnionSamePrnt
{
}

public interface ItestPrntUnionSamePrnt
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}
