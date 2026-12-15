//HintName: test_+Simple_Intf.gen.cs
// Generated from {CurrentDirectory}+Simple.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp__Simple;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnBoolDescr
  : IGqlpDomainBoolean
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnBoolPrnt
  : ItestPrntDmnBoolPrnt
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntDmnBoolPrnt
  : IGqlpDomainBoolean
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnBoolPrntDescr
  : ItestPrntDmnBoolPrntDescr
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntDmnBoolPrntDescr
  : IGqlpDomainBoolean
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumAll
  : IGqlpDomainEnum
{
  new testEnumDmnEnumAll? Value { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDmnEnumAll
{
  dmnEnumAll,
  enum_dmnEnumAll,
  dmnEnumAllValue,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumAllDescr
  : IGqlpDomainEnum
{
  new testEnumDmnEnumAllDescr? Value { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDmnEnumAllDescr
{
  dmnEnumAllDescr,
  enum_dmnEnumAllDescr,
  dmnEnumAllDescrValue,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumAllPrnt
  : IGqlpDomainEnum
{
  new testEnumDmnEnumAllPrnt? Value { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDmnEnumAllPrnt
{
  prnt_dmnEnumAllPrnt = testPrntDmnEnumAllPrnt.prnt_dmnEnumAllPrnt,
  dmnEnumAllPrntPrnt = testPrntDmnEnumAllPrnt.dmnEnumAllPrntPrnt,
  dmnEnumAllPrnt,
  dmnEnumAllPrntValue,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testPrntDmnEnumAllPrnt
{
  prnt_dmnEnumAllPrnt,
  dmnEnumAllPrntPrnt,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumDescr
  : IGqlpDomainEnum
{
  new testEnumDmnEnumDescr? Value { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDmnEnumDescr
{
  dmnEnumDescr,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumExcl
  : IGqlpDomainEnum
{
  new testEnumDmnEnumExcl? Value { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDmnEnumExcl
{
  dmnEnumExcl,
  enum_dmnEnumExcl,
  dmnEnumExclValue,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumExclPrnt
  : IGqlpDomainEnum
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDmnEnumExclPrnt
{
  prnt_dmnEnumExclPrnt = testPrntDmnEnumExclPrnt.prnt_dmnEnumExclPrnt,
  dmnEnumExclPrntPrnt = testPrntDmnEnumExclPrnt.dmnEnumExclPrntPrnt,
  dmnEnumExclPrnt,
  dmnEnumExclPrntValue,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testPrntDmnEnumExclPrnt
{
  prnt_dmnEnumExclPrnt,
  dmnEnumExclPrntPrnt,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumLabel
  : IGqlpDomainEnum
{
  new testEnumDmnEnumLabel? Value { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDmnEnumLabel
{
  dmnEnumLabel,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumPrnt
  : ItestPrntDmnEnumPrnt
{
  new testEnumDmnEnumPrnt? Value { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntDmnEnumPrnt
  : IGqlpDomainEnum
{
  new testEnumDmnEnumPrnt? Value { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDmnEnumPrnt
{
  enum_dmnEnumPrnt,
  prnt_dmnEnumPrnt,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumPrntDescr
  : ItestPrntDmnEnumPrntDescr
{
  new testEnumDmnEnumPrntDescr? Value { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntDmnEnumPrntDescr
  : IGqlpDomainEnum
{
  new testEnumDmnEnumPrntDescr? Value { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDmnEnumPrntDescr
{
  enum_dmnEnumPrntDescr,
  prnt_dmnEnumPrntDescr,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumUnq
  : IGqlpDomainEnum
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDmnEnumUnq
{
  enum_dmnEnumUnq,
  dmnEnumUnq,
  dmnEnumUnqValue,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testDupDmnEnumUnq
{
  dmnEnumUnq,
  dup_dmnEnumUnq,
  dmnEnumUnqDup,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumUnqPrnt
  : IGqlpDomainEnum
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDmnEnumUnqPrnt
{
  dmnEnumUnqPrnt = testPrntDmnEnumUnqPrnt.dmnEnumUnqPrnt,
  prnt_dmnEnumUnqPrnt = testPrntDmnEnumUnqPrnt.prnt_dmnEnumUnqPrnt,
  dmnEnumUnqPrntPrnt = testPrntDmnEnumUnqPrnt.dmnEnumUnqPrntPrnt,
  enum_dmnEnumUnqPrnt,
  dmnEnumUnqPrntValue,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testPrntDmnEnumUnqPrnt
{
  dmnEnumUnqPrnt,
  prnt_dmnEnumUnqPrnt,
  dmnEnumUnqPrntPrnt,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testDupDmnEnumUnqPrnt
{
  dmnEnumUnqPrnt,
  dup_dmnEnumUnqPrnt,
  dmnEnumUnqPrntDup,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumValue
  : IGqlpDomainEnum
{
  new testEnumDmnEnumValue? Value { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDmnEnumValue
{
  dmnEnumValue,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnEnumValuePrnt
  : IGqlpDomainEnum
{
  new testEnumDmnEnumValuePrnt? Value { get; }
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDmnEnumValuePrnt
{
  prnt_dmnEnumValuePrnt = testPrntDmnEnumValuePrnt.prnt_dmnEnumValuePrnt,
  dmnEnumValuePrnt,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testPrntDmnEnumValuePrnt
{
  prnt_dmnEnumValuePrnt,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnNmbrDescr
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnNmbrPrnt
  : ItestPrntDmnNmbrPrnt
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntDmnNmbrPrnt
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRegexDmnNmbrPrnt
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnNmbrPrntDescr
  : ItestPrntDmnNmbrPrntDescr
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntDmnNmbrPrntDescr
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnNmbrPstv
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnNmbrRange
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRegexDmnNmbrRange
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnStrDescr
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnStrNonEmpty
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRegexDmnStrNonEmpty
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnStrPrnt
  : ItestPrntDmnStrPrnt
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntDmnStrPrnt
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestRegexDmnStrPrnt
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestDmnStrPrntDescr
  : ItestPrntDmnStrPrntDescr
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public interface ItestPrntDmnStrPrntDescr
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumDescr
{
  enumDescr,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumPrnt
{
  prnt_enumPrnt = testPrntEnumPrnt.prnt_enumPrnt,
  enumPrnt,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testPrntEnumPrnt
{
  prnt_enumPrnt,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumPrntAlias
{
  prnt_enumPrntAlias = testPrntEnumPrntAlias.prnt_enumPrntAlias,
  val_enumPrntAlias,
  prnt_enumPrntAlias,
  enumPrntAlias = prnt_enumPrntAlias,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testPrntEnumPrntAlias
{
  prnt_enumPrntAlias,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumPrntDescr
{
  prnt_enumPrntDescr = testPrntEnumPrntDescr.prnt_enumPrntDescr,
  enumPrntDescr,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testPrntEnumPrntDescr
{
  prnt_enumPrntDescr,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testEnumPrntDup
{
  prnt_enumPrntDup = testPrntEnumPrntDup.prnt_enumPrntDup,
  enumPrntDup = testPrntEnumPrntDup.prnt_enumPrntDup,
  enumPrntDup,
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public enum testPrntEnumPrntDup
{
  prnt_enumPrntDup,
  enumPrntDup = prnt_enumPrntDup,
}

public interface ItestUnionDescr
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}

public interface ItestUnionPrnt
  : ItestPrntUnionPrnt
{
}

public interface ItestPrntUnionPrnt
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}

public interface ItestUnionPrntDescr
  : ItestPrntUnionPrntDescr
{
}

public interface ItestPrntUnionPrntDescr
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}

public interface ItestUnionPrntDup
  : ItestPrntUnionPrntDup
{
}

public interface ItestPrntUnionPrntDup
  : IGqlpInterfaceBase
{
  bool HasA<T>();
  T AsA<T>();
}
