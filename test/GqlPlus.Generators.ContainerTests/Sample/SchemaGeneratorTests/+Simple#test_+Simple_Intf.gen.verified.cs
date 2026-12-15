//HintName: test_+Simple_Intf.gen.cs
// Generated from {CurrentDirectory}+Simple.graphql+
//   with GeneratorOption: BaseType: Interface, BaseName: IGqlpInterfaceBase, GeneratorType: Intf
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp__Simple;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnBoolDescr
  : IGqlpDomainBoolean
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnBoolPrnt
  : ItestPrntDmnBoolPrnt
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDmnBoolPrnt
  : IGqlpDomainBoolean
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnBoolPrntDescr
  : ItestPrntDmnBoolPrntDescr
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDmnBoolPrntDescr
  : IGqlpDomainBoolean
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumAll
  : IGqlpDomainEnum
{
  new testEnumDmnEnumAll? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumAll
{
  dmnEnumAll,
  enum_dmnEnumAll,
  dmnEnumAllValue,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumAllDescr
  : IGqlpDomainEnum
{
  new testEnumDmnEnumAllDescr? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumAllDescr
{
  dmnEnumAllDescr,
  enum_dmnEnumAllDescr,
  dmnEnumAllDescrValue,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumAllPrnt
  : IGqlpDomainEnum
{
  new testEnumDmnEnumAllPrnt? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumAllPrnt
{
  prnt_dmnEnumAllPrnt = testPrntDmnEnumAllPrnt.prnt_dmnEnumAllPrnt,
  dmnEnumAllPrntPrnt = testPrntDmnEnumAllPrnt.dmnEnumAllPrntPrnt,
  dmnEnumAllPrnt,
  dmnEnumAllPrntValue,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testPrntDmnEnumAllPrnt
{
  prnt_dmnEnumAllPrnt,
  dmnEnumAllPrntPrnt,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumDescr
  : IGqlpDomainEnum
{
  new testEnumDmnEnumDescr? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumDescr
{
  dmnEnumDescr,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumExcl
  : IGqlpDomainEnum
{
  new testEnumDmnEnumExcl? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumExcl
{
  dmnEnumExcl,
  enum_dmnEnumExcl,
  dmnEnumExclValue,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumExclPrnt
  : IGqlpDomainEnum
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumExclPrnt
{
  prnt_dmnEnumExclPrnt = testPrntDmnEnumExclPrnt.prnt_dmnEnumExclPrnt,
  dmnEnumExclPrntPrnt = testPrntDmnEnumExclPrnt.dmnEnumExclPrntPrnt,
  dmnEnumExclPrnt,
  dmnEnumExclPrntValue,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testPrntDmnEnumExclPrnt
{
  prnt_dmnEnumExclPrnt,
  dmnEnumExclPrntPrnt,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumLabel
  : IGqlpDomainEnum
{
  new testEnumDmnEnumLabel? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumLabel
{
  dmnEnumLabel,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumPrnt
  : ItestPrntDmnEnumPrnt
{
  new testEnumDmnEnumPrnt? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDmnEnumPrnt
  : IGqlpDomainEnum
{
  new testEnumDmnEnumPrnt? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumPrnt
{
  enum_dmnEnumPrnt,
  prnt_dmnEnumPrnt,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumPrntDescr
  : ItestPrntDmnEnumPrntDescr
{
  new testEnumDmnEnumPrntDescr? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDmnEnumPrntDescr
  : IGqlpDomainEnum
{
  new testEnumDmnEnumPrntDescr? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumPrntDescr
{
  enum_dmnEnumPrntDescr,
  prnt_dmnEnumPrntDescr,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumUnq
  : IGqlpDomainEnum
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumUnq
{
  enum_dmnEnumUnq,
  dmnEnumUnq,
  dmnEnumUnqValue,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testDupDmnEnumUnq
{
  dmnEnumUnq,
  dup_dmnEnumUnq,
  dmnEnumUnqDup,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumUnqPrnt
  : IGqlpDomainEnum
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumUnqPrnt
{
  dmnEnumUnqPrnt = testPrntDmnEnumUnqPrnt.dmnEnumUnqPrnt,
  prnt_dmnEnumUnqPrnt = testPrntDmnEnumUnqPrnt.prnt_dmnEnumUnqPrnt,
  dmnEnumUnqPrntPrnt = testPrntDmnEnumUnqPrnt.dmnEnumUnqPrntPrnt,
  enum_dmnEnumUnqPrnt,
  dmnEnumUnqPrntValue,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testPrntDmnEnumUnqPrnt
{
  dmnEnumUnqPrnt,
  prnt_dmnEnumUnqPrnt,
  dmnEnumUnqPrntPrnt,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testDupDmnEnumUnqPrnt
{
  dmnEnumUnqPrnt,
  dup_dmnEnumUnqPrnt,
  dmnEnumUnqPrntDup,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumValue
  : IGqlpDomainEnum
{
  new testEnumDmnEnumValue? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumValue
{
  dmnEnumValue,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnEnumValuePrnt
  : IGqlpDomainEnum
{
  new testEnumDmnEnumValuePrnt? Value { get; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDmnEnumValuePrnt
{
  prnt_dmnEnumValuePrnt = testPrntDmnEnumValuePrnt.prnt_dmnEnumValuePrnt,
  dmnEnumValuePrnt,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testPrntDmnEnumValuePrnt
{
  prnt_dmnEnumValuePrnt,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnNmbrDescr
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnNmbrPrnt
  : ItestPrntDmnNmbrPrnt
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDmnNmbrPrnt
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRegexDmnNmbrPrnt
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnNmbrPrntDescr
  : ItestPrntDmnNmbrPrntDescr
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDmnNmbrPrntDescr
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnNmbrPstv
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnNmbrRange
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRegexDmnNmbrRange
  : IGqlpDomainNumber
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnStrDescr
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnStrNonEmpty
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRegexDmnStrNonEmpty
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnStrPrnt
  : ItestPrntDmnStrPrnt
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDmnStrPrnt
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestRegexDmnStrPrnt
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestDmnStrPrntDescr
  : ItestPrntDmnStrPrntDescr
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public interface ItestPrntDmnStrPrntDescr
  : IGqlpDomainString
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumDescr
{
  enumDescr,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumPrnt
{
  prnt_enumPrnt = testPrntEnumPrnt.prnt_enumPrnt,
  enumPrnt,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testPrntEnumPrnt
{
  prnt_enumPrnt,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumPrntAlias
{
  prnt_enumPrntAlias = testPrntEnumPrntAlias.prnt_enumPrntAlias,
  val_enumPrntAlias,
  prnt_enumPrntAlias,
  enumPrntAlias = prnt_enumPrntAlias,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testPrntEnumPrntAlias
{
  prnt_enumPrntAlias,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumPrntDescr
{
  prnt_enumPrntDescr = testPrntEnumPrntDescr.prnt_enumPrntDescr,
  enumPrntDescr,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testPrntEnumPrntDescr
{
  prnt_enumPrntDescr,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public enum testEnumPrntDup
{
  prnt_enumPrntDup = testPrntEnumPrntDup.prnt_enumPrntDup,
  enumPrntDup = testPrntEnumPrntDup.prnt_enumPrntDup,
  enumPrntDup,
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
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
