//HintName: test_Enum_Model.gen.cs
// Generated from {CurrentDirectory}Enum.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Enum;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_EnumLabel
  : test_Aliased
  , Itest_EnumLabel
{
  public Itest_EnumLabelObject? As__EnumLabel { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_EnumLabelObject
  : test_AliasedObject
  , Itest_EnumLabelObject
{
  public Itest_Name EnumType { get; set; }

  public test_EnumLabelObject
    ( Itest_Name penumType
    )
  {
    EnumType = penumType;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_EnumValue
  : test_TypeRef<Itest_TypeKind>
  , Itest_EnumValue
{
  public Itest_EnumValueObject? As__EnumValue { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_EnumValueObject
  : test_TypeRefObject<Itest_TypeKind>
  , Itest_EnumValueObject
{
  public Itest_Name Label { get; set; }

  public test_EnumValueObject
    ( Itest_Name plabel
    )
  {
    Label = plabel;
  }
}
