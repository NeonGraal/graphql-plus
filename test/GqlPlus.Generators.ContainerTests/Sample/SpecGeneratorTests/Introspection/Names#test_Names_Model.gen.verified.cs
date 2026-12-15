//HintName: test_Names_Model.gen.cs
// Generated from {CurrentDirectory}Names.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpModelBase, GeneratorType: Model
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Names;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Aliased
  : test_Named
  , Itest_Aliased
{
  public Itest_AliasedObject? As__Aliased { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_AliasedObject
  : test_NamedObject
  , Itest_AliasedObject
{
  public ICollection<Itest_Name> Aliases { get; set; }

  public test_AliasedObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , ICollection<Itest_Name> paliases
    ) : base(pdescription, pname)
  {
    Aliases = paliases;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Named
  : test_Described
  , Itest_Named
{
  public Itest_NamedObject? As__Named { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_NamedObject
  : test_DescribedObject
  , Itest_NamedObject
{
  public Itest_Name Name { get; set; }

  public test_NamedObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    ) : base(pdescription)
  {
    Name = pname;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_Described
  : GqlpModelBase
  , Itest_Described
{
  public Itest_DescribedObject? As__Described { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_DescribedObject
  : GqlpModelBase
  , Itest_DescribedObject
{
  public ICollection<string> Description { get; set; }

  public test_DescribedObject
    ( ICollection<string> pdescription
    )
  {
    Description = pdescription;
  }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_AndType
  : test_Named
  , Itest_AndType
{
  public Itest_Type? As_Type { get; set; }
  public Itest_AndTypeObject? As__AndType { get; set; }
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public class test_AndTypeObject
  : test_NamedObject
  , Itest_AndTypeObject
{
  public Itest_Type Type { get; set; }

  public test_AndTypeObject
    ( ICollection<string> pdescription
    , Itest_Name pname
    , Itest_Type ptype
    ) : base(pdescription, pname)
  {
    Type = ptype;
  }
}
