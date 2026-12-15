//HintName: test_+Merges_Enc.gen.cs
// Generated from {CurrentDirectory}+Merges.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp__Merges;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCtgrEncoder : IEncoder<ItestCtgrObject>
{
  public IGqlpValue Encode(ItestCtgrObject input)
    => new GqlpUnit();

  internal static testCtgrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCtgrAliasEncoder : IEncoder<ItestCtgrAliasObject>
{
  public IGqlpValue Encode(ItestCtgrAliasObject input)
    => new GqlpUnit();

  internal static testCtgrAliasEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCtgrDescrEncoder : IEncoder<ItestCtgrDescrObject>
{
  public IGqlpValue Encode(ItestCtgrDescrObject input)
    => new GqlpUnit();

  internal static testCtgrDescrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testCtgrModEncoder : IEncoder<ItestCtgrModObject>
{
  public IGqlpValue Encode(ItestCtgrModObject input)
    => new GqlpUnit();

  internal static testCtgrModEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInDrctParamEncoder : IEncoder<ItestInDrctParamObject>
{
  public IGqlpValue Encode(ItestInDrctParamObject input)
    => new GqlpUnit();

  internal static testInDrctParamEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnAliasEncoder : IEncoder<ItestDmnAlias>
{
  public IGqlpValue Encode(ItestDmnAlias input)
    => input.Value!.Encode();

  internal static testDmnAliasEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnBoolEncoder : IEncoder<ItestDmnBool>
{
  public IGqlpValue Encode(ItestDmnBool input)
    => input.Value!.Encode();

  internal static testDmnBoolEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnBoolDiffEncoder : IEncoder<ItestDmnBoolDiff>
{
  public IGqlpValue Encode(ItestDmnBoolDiff input)
    => input.Value!.Encode();

  internal static testDmnBoolDiffEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnBoolSameEncoder : IEncoder<ItestDmnBoolSame>
{
  public IGqlpValue Encode(ItestDmnBoolSame input)
    => input.Value!.Encode();

  internal static testDmnBoolSameEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumDiffEncoder : IEncoder<ItestDmnEnumDiff>
{
  public IGqlpValue Encode(ItestDmnEnumDiff input)
    => input.Value?.EncodeEnum("bool")!;

  internal static testDmnEnumDiffEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumSameEncoder : IEncoder<ItestDmnEnumSame>
{
  public IGqlpValue Encode(ItestDmnEnumSame input)
    => input.Value?.EncodeEnum("bool")!;

  internal static testDmnEnumSameEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnNmbrEncoder : IEncoder<ItestDmnNmbr>
{
  public IGqlpValue Encode(ItestDmnNmbr input)
    => input.Value!.Encode();

  internal static testDmnNmbrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnNmbrDiffEncoder : IEncoder<ItestDmnNmbrDiff>
{
  public IGqlpValue Encode(ItestDmnNmbrDiff input)
    => input.Value!.Encode();

  internal static testDmnNmbrDiffEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnNmbrSameEncoder : IEncoder<ItestDmnNmbrSame>
{
  public IGqlpValue Encode(ItestDmnNmbrSame input)
    => input.Value!.Encode();

  internal static testDmnNmbrSameEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnStrEncoder : IEncoder<ItestDmnStr>
{
  public IGqlpValue Encode(ItestDmnStr input)
    => input.Value!.Encode();

  internal static testDmnStrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnStrDiffEncoder : IEncoder<ItestDmnStrDiff>
{
  public IGqlpValue Encode(ItestDmnStrDiff input)
    => input.Value!.Encode();

  internal static testDmnStrDiffEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnStrSameEncoder : IEncoder<ItestDmnStrSame>
{
  public IGqlpValue Encode(ItestDmnStrSame input)
    => input.Value!.Encode();

  internal static testDmnStrSameEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumAliasEncoder : IEncoder<testEnumAlias>
{
  public IGqlpValue Encode(testEnumAlias input)
    => input.EncodeEnum("EnumAlias");

  internal static testEnumAliasEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDiffEncoder : IEncoder<testEnumDiff>
{
  public IGqlpValue Encode(testEnumDiff input)
    => input.EncodeEnum("EnumDiff");

  internal static testEnumDiffEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumSameEncoder : IEncoder<testEnumSame>
{
  public IGqlpValue Encode(testEnumSame input)
    => input.EncodeEnum("EnumSame");

  internal static testEnumSameEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumSamePrntEncoder : IEncoder<testEnumSamePrnt>
{
  public IGqlpValue Encode(testEnumSamePrnt input)
    => input.EncodeEnum("EnumSamePrnt");

  internal static testEnumSamePrntEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntEnumSamePrntEncoder : IEncoder<testPrntEnumSamePrnt>
{
  public IGqlpValue Encode(testPrntEnumSamePrnt input)
    => input.EncodeEnum("PrntEnumSamePrnt");

  internal static testPrntEnumSamePrntEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumValueAliasEncoder : IEncoder<testEnumValueAlias>
{
  public IGqlpValue Encode(testEnumValueAlias input)
    => input.EncodeEnum("EnumValueAlias");

  internal static testEnumValueAliasEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjDualEncoder : IEncoder<ItestObjDualObject>
{
  public IGqlpValue Encode(ItestObjDualObject input)
    => new GqlpUnit();

  internal static testObjDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjInpEncoder : IEncoder<ItestObjInpObject>
{
  public IGqlpValue Encode(ItestObjInpObject input)
    => new GqlpUnit();

  internal static testObjInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjOutpEncoder : IEncoder<ItestObjOutpObject>
{
  public IGqlpValue Encode(ItestObjOutpObject input)
    => new GqlpUnit();

  internal static testObjOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAliasDualEncoder : IEncoder<ItestObjAliasDualObject>
{
  public IGqlpValue Encode(ItestObjAliasDualObject input)
    => new GqlpUnit();

  internal static testObjAliasDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAliasInpEncoder : IEncoder<ItestObjAliasInpObject>
{
  public IGqlpValue Encode(ItestObjAliasInpObject input)
    => new GqlpUnit();

  internal static testObjAliasInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAliasOutpEncoder : IEncoder<ItestObjAliasOutpObject>
{
  public IGqlpValue Encode(ItestObjAliasOutpObject input)
    => new GqlpUnit();

  internal static testObjAliasOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltDualEncoder : IEncoder<ItestObjAltDualObject>
{
  public IGqlpValue Encode(ItestObjAltDualObject input)
    => new GqlpUnit();

  internal static testObjAltDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltDualTypeEncoder : IEncoder<ItestObjAltDualTypeObject>
{
  public IGqlpValue Encode(ItestObjAltDualTypeObject input)
    => new GqlpUnit();

  internal static testObjAltDualTypeEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltInpEncoder : IEncoder<ItestObjAltInpObject>
{
  public IGqlpValue Encode(ItestObjAltInpObject input)
    => new GqlpUnit();

  internal static testObjAltInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltInpTypeEncoder : IEncoder<ItestObjAltInpTypeObject>
{
  public IGqlpValue Encode(ItestObjAltInpTypeObject input)
    => new GqlpUnit();

  internal static testObjAltInpTypeEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltOutpEncoder : IEncoder<ItestObjAltOutpObject>
{
  public IGqlpValue Encode(ItestObjAltOutpObject input)
    => new GqlpUnit();

  internal static testObjAltOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltOutpTypeEncoder : IEncoder<ItestObjAltOutpTypeObject>
{
  public IGqlpValue Encode(ItestObjAltOutpTypeObject input)
    => new GqlpUnit();

  internal static testObjAltOutpTypeEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltEnumDualEncoder : IEncoder<ItestObjAltEnumDualObject>
{
  public IGqlpValue Encode(ItestObjAltEnumDualObject input)
    => new GqlpUnit();

  internal static testObjAltEnumDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltEnumInpEncoder : IEncoder<ItestObjAltEnumInpObject>
{
  public IGqlpValue Encode(ItestObjAltEnumInpObject input)
    => new GqlpUnit();

  internal static testObjAltEnumInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltEnumOutpEncoder : IEncoder<ItestObjAltEnumOutpObject>
{
  public IGqlpValue Encode(ItestObjAltEnumOutpObject input)
    => new GqlpUnit();

  internal static testObjAltEnumOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjCnstDualEncoder<TType>(
  IEncoderRepository encoders
) : IEncoder<ItestObjCnstDualObject<TType>>
{
  private readonly Encoder<TType> _type = encoders.EncoderFor<TType>();
  public IGqlpValue Encode(ItestObjCnstDualObject<TType> input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _type)
      .AddEncoded("str", input.Str, _type);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjCnstInpEncoder<TType>(
  IEncoderRepository encoders
) : IEncoder<ItestObjCnstInpObject<TType>>
{
  private readonly Encoder<TType> _type = encoders.EncoderFor<TType>();
  public IGqlpValue Encode(ItestObjCnstInpObject<TType> input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _type)
      .AddEncoded("str", input.Str, _type);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjCnstOutpEncoder<TType>(
  IEncoderRepository encoders
) : IEncoder<ItestObjCnstOutpObject<TType>>
{
  private readonly Encoder<TType> _type = encoders.EncoderFor<TType>();
  public IGqlpValue Encode(ItestObjCnstOutpObject<TType> input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _type)
      .AddEncoded("str", input.Str, _type);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldDualEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestObjFieldDualObject>
{
  private readonly Encoder<ItestFldObjFieldDual> _itestFldObjFieldDual = encoders.EncoderFor<ItestFldObjFieldDual>();
  public IGqlpValue Encode(ItestObjFieldDualObject input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _itestFldObjFieldDual);

  internal static testObjFieldDualEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldObjFieldDualEncoder : IEncoder<ItestFldObjFieldDualObject>
{
  public IGqlpValue Encode(ItestFldObjFieldDualObject input)
    => new GqlpUnit();

  internal static testFldObjFieldDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldInpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestObjFieldInpObject>
{
  private readonly Encoder<ItestFldObjFieldInp> _itestFldObjFieldInp = encoders.EncoderFor<ItestFldObjFieldInp>();
  public IGqlpValue Encode(ItestObjFieldInpObject input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _itestFldObjFieldInp);

  internal static testObjFieldInpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldObjFieldInpEncoder : IEncoder<ItestFldObjFieldInpObject>
{
  public IGqlpValue Encode(ItestFldObjFieldInpObject input)
    => new GqlpUnit();

  internal static testFldObjFieldInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldOutpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestObjFieldOutpObject>
{
  private readonly Encoder<ItestFldObjFieldOutp> _itestFldObjFieldOutp = encoders.EncoderFor<ItestFldObjFieldOutp>();
  public IGqlpValue Encode(ItestObjFieldOutpObject input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _itestFldObjFieldOutp);

  internal static testObjFieldOutpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldObjFieldOutpEncoder : IEncoder<ItestFldObjFieldOutpObject>
{
  public IGqlpValue Encode(ItestFldObjFieldOutpObject input)
    => new GqlpUnit();

  internal static testFldObjFieldOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldAliasDualEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestObjFieldAliasDualObject>
{
  private readonly Encoder<ItestFldObjFieldAliasDual> _itestFldObjFieldAliasDual = encoders.EncoderFor<ItestFldObjFieldAliasDual>();
  public IGqlpValue Encode(ItestObjFieldAliasDualObject input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _itestFldObjFieldAliasDual);

  internal static testObjFieldAliasDualEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldObjFieldAliasDualEncoder : IEncoder<ItestFldObjFieldAliasDualObject>
{
  public IGqlpValue Encode(ItestFldObjFieldAliasDualObject input)
    => new GqlpUnit();

  internal static testFldObjFieldAliasDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldAliasInpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestObjFieldAliasInpObject>
{
  private readonly Encoder<ItestFldObjFieldAliasInp> _itestFldObjFieldAliasInp = encoders.EncoderFor<ItestFldObjFieldAliasInp>();
  public IGqlpValue Encode(ItestObjFieldAliasInpObject input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _itestFldObjFieldAliasInp);

  internal static testObjFieldAliasInpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldObjFieldAliasInpEncoder : IEncoder<ItestFldObjFieldAliasInpObject>
{
  public IGqlpValue Encode(ItestFldObjFieldAliasInpObject input)
    => new GqlpUnit();

  internal static testFldObjFieldAliasInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldAliasOutpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestObjFieldAliasOutpObject>
{
  private readonly Encoder<ItestFldObjFieldAliasOutp> _itestFldObjFieldAliasOutp = encoders.EncoderFor<ItestFldObjFieldAliasOutp>();
  public IGqlpValue Encode(ItestObjFieldAliasOutpObject input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field, _itestFldObjFieldAliasOutp);

  internal static testObjFieldAliasOutpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldObjFieldAliasOutpEncoder : IEncoder<ItestFldObjFieldAliasOutpObject>
{
  public IGqlpValue Encode(ItestFldObjFieldAliasOutpObject input)
    => new GqlpUnit();

  internal static testFldObjFieldAliasOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldEnumAliasDualEncoder : IEncoder<ItestObjFieldEnumAliasDualObject>
{
  public IGqlpValue Encode(ItestObjFieldEnumAliasDualObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testObjFieldEnumAliasDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldEnumAliasInpEncoder : IEncoder<ItestObjFieldEnumAliasInpObject>
{
  public IGqlpValue Encode(ItestObjFieldEnumAliasInpObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testObjFieldEnumAliasInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldEnumAliasOutpEncoder : IEncoder<ItestObjFieldEnumAliasOutpObject>
{
  public IGqlpValue Encode(ItestObjFieldEnumAliasOutpObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testObjFieldEnumAliasOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldEnumValueDualEncoder : IEncoder<ItestObjFieldEnumValueDualObject>
{
  public IGqlpValue Encode(ItestObjFieldEnumValueDualObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testObjFieldEnumValueDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldEnumValueInpEncoder : IEncoder<ItestObjFieldEnumValueInpObject>
{
  public IGqlpValue Encode(ItestObjFieldEnumValueInpObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testObjFieldEnumValueInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldEnumValueOutpEncoder : IEncoder<ItestObjFieldEnumValueOutpObject>
{
  public IGqlpValue Encode(ItestObjFieldEnumValueOutpObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testObjFieldEnumValueOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldTypeAliasDualEncoder : IEncoder<ItestObjFieldTypeAliasDualObject>
{
  public IGqlpValue Encode(ItestObjFieldTypeAliasDualObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testObjFieldTypeAliasDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldTypeAliasInpEncoder : IEncoder<ItestObjFieldTypeAliasInpObject>
{
  public IGqlpValue Encode(ItestObjFieldTypeAliasInpObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testObjFieldTypeAliasInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldTypeAliasOutpEncoder : IEncoder<ItestObjFieldTypeAliasOutpObject>
{
  public IGqlpValue Encode(ItestObjFieldTypeAliasOutpObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testObjFieldTypeAliasOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjParamDualEncoder<TTest,TType>(
  IEncoderRepository encoders
) : IEncoder<ItestObjParamDualObject<TTest,TType>>
{
  private readonly Encoder<TTest> _test = encoders.EncoderFor<TTest>();
  private readonly Encoder<TType> _type = encoders.EncoderFor<TType>();
  public IGqlpValue Encode(ItestObjParamDualObject<TTest,TType> input)
    => new GqlpUnit()
      .AddEncoded("test", input.Test, _test)
      .AddEncoded("type", input.Type, _type);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjParamInpEncoder<TTest,TType>(
  IEncoderRepository encoders
) : IEncoder<ItestObjParamInpObject<TTest,TType>>
{
  private readonly Encoder<TTest> _test = encoders.EncoderFor<TTest>();
  private readonly Encoder<TType> _type = encoders.EncoderFor<TType>();
  public IGqlpValue Encode(ItestObjParamInpObject<TTest,TType> input)
    => new GqlpUnit()
      .AddEncoded("test", input.Test, _test)
      .AddEncoded("type", input.Type, _type);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjParamOutpEncoder<TTest,TType>(
  IEncoderRepository encoders
) : IEncoder<ItestObjParamOutpObject<TTest,TType>>
{
  private readonly Encoder<TTest> _test = encoders.EncoderFor<TTest>();
  private readonly Encoder<TType> _type = encoders.EncoderFor<TType>();
  public IGqlpValue Encode(ItestObjParamOutpObject<TTest,TType> input)
    => new GqlpUnit()
      .AddEncoded("test", input.Test, _test)
      .AddEncoded("type", input.Type, _type);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjParamDupDualEncoder<TTest>(
  IEncoderRepository encoders
) : IEncoder<ItestObjParamDupDualObject<TTest>>
{
  private readonly Encoder<TTest> _test = encoders.EncoderFor<TTest>();
  public IGqlpValue Encode(ItestObjParamDupDualObject<TTest> input)
    => new GqlpUnit()
      .AddEncoded("test", input.Test, _test)
      .AddEncoded("type", input.Type, _test);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjParamDupInpEncoder<TTest>(
  IEncoderRepository encoders
) : IEncoder<ItestObjParamDupInpObject<TTest>>
{
  private readonly Encoder<TTest> _test = encoders.EncoderFor<TTest>();
  public IGqlpValue Encode(ItestObjParamDupInpObject<TTest> input)
    => new GqlpUnit()
      .AddEncoded("test", input.Test, _test)
      .AddEncoded("type", input.Type, _test);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjParamDupOutpEncoder<TTest>(
  IEncoderRepository encoders
) : IEncoder<ItestObjParamDupOutpObject<TTest>>
{
  private readonly Encoder<TTest> _test = encoders.EncoderFor<TTest>();
  public IGqlpValue Encode(ItestObjParamDupOutpObject<TTest> input)
    => new GqlpUnit()
      .AddEncoded("test", input.Test, _test)
      .AddEncoded("type", input.Type, _test);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjPrntDualEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestObjPrntDualObject>
{
  private readonly Encoder<ItestRefObjPrntDualObject> _itestRefObjPrntDual = encoders.EncoderFor<ItestRefObjPrntDualObject>();
  public IGqlpValue Encode(ItestObjPrntDualObject input)
    => _itestRefObjPrntDual.Encode(input);

  internal static testObjPrntDualEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefObjPrntDualEncoder : IEncoder<ItestRefObjPrntDualObject>
{
  public IGqlpValue Encode(ItestRefObjPrntDualObject input)
    => new GqlpUnit();

  internal static testRefObjPrntDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjPrntInpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestObjPrntInpObject>
{
  private readonly Encoder<ItestRefObjPrntInpObject> _itestRefObjPrntInp = encoders.EncoderFor<ItestRefObjPrntInpObject>();
  public IGqlpValue Encode(ItestObjPrntInpObject input)
    => _itestRefObjPrntInp.Encode(input);

  internal static testObjPrntInpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefObjPrntInpEncoder : IEncoder<ItestRefObjPrntInpObject>
{
  public IGqlpValue Encode(ItestRefObjPrntInpObject input)
    => new GqlpUnit();

  internal static testRefObjPrntInpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjPrntOutpEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestObjPrntOutpObject>
{
  private readonly Encoder<ItestRefObjPrntOutpObject> _itestRefObjPrntOutp = encoders.EncoderFor<ItestRefObjPrntOutpObject>();
  public IGqlpValue Encode(ItestObjPrntOutpObject input)
    => _itestRefObjPrntOutp.Encode(input);

  internal static testObjPrntOutpEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefObjPrntOutpEncoder : IEncoder<ItestRefObjPrntOutpObject>
{
  public IGqlpValue Encode(ItestRefObjPrntOutpObject input)
    => new GqlpUnit();

  internal static testRefObjPrntOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testOpEncoder : IEncoder<ItestOpObject>
{
  public IGqlpValue Encode(ItestOpObject input)
    => new GqlpUnit();

  internal static testOpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testOutpFieldParamEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestOutpFieldParamObject>
{
  private readonly Encoder<ItestFldOutpFieldParam> _itestFldOutpFieldParam = encoders.EncoderFor<ItestFldOutpFieldParam>();
  public IGqlpValue Encode(ItestOutpFieldParamObject input)
    => new GqlpUnit()
      .AddEncoded("field", input.Field(), _itestFldOutpFieldParam);

  internal static testOutpFieldParamEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testOutpFieldParam1Encoder : IEncoder<ItestOutpFieldParam1Object>
{
  public IGqlpValue Encode(ItestOutpFieldParam1Object input)
    => new GqlpUnit();

  internal static testOutpFieldParam1Encoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testOutpFieldParam2Encoder : IEncoder<ItestOutpFieldParam2Object>
{
  public IGqlpValue Encode(ItestOutpFieldParam2Object input)
    => new GqlpUnit();

  internal static testOutpFieldParam2Encoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldOutpFieldParamEncoder : IEncoder<ItestFldOutpFieldParamObject>
{
  public IGqlpValue Encode(ItestFldOutpFieldParamObject input)
    => new GqlpUnit();

  internal static testFldOutpFieldParamEncoder Factory(IEncoderRepository _) => new();
}

internal class testUnionAliasEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestUnionAlias>
{
  private readonly Encoder<bool> _boolean = encoders.EncoderFor<bool>();
  private readonly Encoder<decimal> _number = encoders.EncoderFor<decimal>();
  public IGqlpValue Encode(ItestUnionAlias input)
    => input.HasA<bool>() ? _boolean.Encode(input.AsA<bool>())
     : input.HasA<decimal>() ? _number.Encode(input.AsA<decimal>())
     : new GqlpUnit();

  internal static testUnionAliasEncoder Factory(IEncoderRepository r) => new(r);
}

internal class testUnionDiffEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestUnionDiff>
{
  private readonly Encoder<bool> _boolean = encoders.EncoderFor<bool>();
  private readonly Encoder<decimal> _number = encoders.EncoderFor<decimal>();
  public IGqlpValue Encode(ItestUnionDiff input)
    => input.HasA<bool>() ? _boolean.Encode(input.AsA<bool>())
     : input.HasA<decimal>() ? _number.Encode(input.AsA<decimal>())
     : new GqlpUnit();

  internal static testUnionDiffEncoder Factory(IEncoderRepository r) => new(r);
}

internal class testUnionSameEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestUnionSame>
{
  private readonly Encoder<bool> _boolean = encoders.EncoderFor<bool>();
  public IGqlpValue Encode(ItestUnionSame input)
    => input.HasA<bool>() ? _boolean.Encode(input.AsA<bool>())
     : new GqlpUnit();

  internal static testUnionSameEncoder Factory(IEncoderRepository r) => new(r);
}

internal class testUnionSamePrntEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestUnionSamePrnt>
{
  private readonly Encoder<bool> _boolean = encoders.EncoderFor<bool>();
  public IGqlpValue Encode(ItestUnionSamePrnt input)
    => input.HasA<bool>() ? _boolean.Encode(input.AsA<bool>())
     : new GqlpUnit();

  internal static testUnionSamePrntEncoder Factory(IEncoderRepository r) => new(r);
}

internal class testPrntUnionSamePrntEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestPrntUnionSamePrnt>
{
  private readonly Encoder<string> _string = encoders.EncoderFor<string>();
  public IGqlpValue Encode(ItestPrntUnionSamePrnt input)
    => input.HasA<string>() ? _string.Encode(input.AsA<string>())
     : new GqlpUnit();

  internal static testPrntUnionSamePrntEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test__MergesEncoders
{
  public static IEncoderRepositoryBuilder Addtest__MergesEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestCtgrObject>(testCtgrEncoder.Factory)
      .AddEncoder<ItestCtgrAliasObject>(testCtgrAliasEncoder.Factory)
      .AddEncoder<ItestCtgrDescrObject>(testCtgrDescrEncoder.Factory)
      .AddEncoder<ItestCtgrModObject>(testCtgrModEncoder.Factory)
      .AddEncoder<ItestInDrctParamObject>(testInDrctParamEncoder.Factory)
      .AddEncoder<ItestDmnAlias>(testDmnAliasEncoder.Factory)
      .AddEncoder<ItestDmnBool>(testDmnBoolEncoder.Factory)
      .AddEncoder<ItestDmnBoolDiff>(testDmnBoolDiffEncoder.Factory)
      .AddEncoder<ItestDmnBoolSame>(testDmnBoolSameEncoder.Factory)
      .AddEncoder<ItestDmnEnumDiff>(testDmnEnumDiffEncoder.Factory)
      .AddEncoder<ItestDmnEnumSame>(testDmnEnumSameEncoder.Factory)
      .AddEncoder<ItestDmnNmbr>(testDmnNmbrEncoder.Factory)
      .AddEncoder<ItestDmnNmbrDiff>(testDmnNmbrDiffEncoder.Factory)
      .AddEncoder<ItestDmnNmbrSame>(testDmnNmbrSameEncoder.Factory)
      .AddEncoder<ItestDmnStr>(testDmnStrEncoder.Factory)
      .AddEncoder<ItestDmnStrDiff>(testDmnStrDiffEncoder.Factory)
      .AddEncoder<ItestDmnStrSame>(testDmnStrSameEncoder.Factory)
      .AddEncoder<testEnumAlias>(testEnumAliasEncoder.Factory)
      .AddEncoder<testEnumDiff>(testEnumDiffEncoder.Factory)
      .AddEncoder<testEnumSame>(testEnumSameEncoder.Factory)
      .AddEncoder<testEnumSamePrnt>(testEnumSamePrntEncoder.Factory)
      .AddEncoder<testPrntEnumSamePrnt>(testPrntEnumSamePrntEncoder.Factory)
      .AddEncoder<testEnumValueAlias>(testEnumValueAliasEncoder.Factory)
      .AddEncoder<ItestObjDualObject>(testObjDualEncoder.Factory)
      .AddEncoder<ItestObjInpObject>(testObjInpEncoder.Factory)
      .AddEncoder<ItestObjOutpObject>(testObjOutpEncoder.Factory)
      .AddEncoder<ItestObjAliasDualObject>(testObjAliasDualEncoder.Factory)
      .AddEncoder<ItestObjAliasInpObject>(testObjAliasInpEncoder.Factory)
      .AddEncoder<ItestObjAliasOutpObject>(testObjAliasOutpEncoder.Factory)
      .AddEncoder<ItestObjAltDualObject>(testObjAltDualEncoder.Factory)
      .AddEncoder<ItestObjAltDualTypeObject>(testObjAltDualTypeEncoder.Factory)
      .AddEncoder<ItestObjAltInpObject>(testObjAltInpEncoder.Factory)
      .AddEncoder<ItestObjAltInpTypeObject>(testObjAltInpTypeEncoder.Factory)
      .AddEncoder<ItestObjAltOutpObject>(testObjAltOutpEncoder.Factory)
      .AddEncoder<ItestObjAltOutpTypeObject>(testObjAltOutpTypeEncoder.Factory)
      .AddEncoder<ItestObjAltEnumDualObject>(testObjAltEnumDualEncoder.Factory)
      .AddEncoder<ItestObjAltEnumInpObject>(testObjAltEnumInpEncoder.Factory)
      .AddEncoder<ItestObjAltEnumOutpObject>(testObjAltEnumOutpEncoder.Factory)
      .AddEncoder<ItestObjFieldDualObject>(testObjFieldDualEncoder.Factory)
      .AddEncoder<ItestFldObjFieldDualObject>(testFldObjFieldDualEncoder.Factory)
      .AddEncoder<ItestObjFieldInpObject>(testObjFieldInpEncoder.Factory)
      .AddEncoder<ItestFldObjFieldInpObject>(testFldObjFieldInpEncoder.Factory)
      .AddEncoder<ItestObjFieldOutpObject>(testObjFieldOutpEncoder.Factory)
      .AddEncoder<ItestFldObjFieldOutpObject>(testFldObjFieldOutpEncoder.Factory)
      .AddEncoder<ItestObjFieldAliasDualObject>(testObjFieldAliasDualEncoder.Factory)
      .AddEncoder<ItestFldObjFieldAliasDualObject>(testFldObjFieldAliasDualEncoder.Factory)
      .AddEncoder<ItestObjFieldAliasInpObject>(testObjFieldAliasInpEncoder.Factory)
      .AddEncoder<ItestFldObjFieldAliasInpObject>(testFldObjFieldAliasInpEncoder.Factory)
      .AddEncoder<ItestObjFieldAliasOutpObject>(testObjFieldAliasOutpEncoder.Factory)
      .AddEncoder<ItestFldObjFieldAliasOutpObject>(testFldObjFieldAliasOutpEncoder.Factory)
      .AddEncoder<ItestObjFieldEnumAliasDualObject>(testObjFieldEnumAliasDualEncoder.Factory)
      .AddEncoder<ItestObjFieldEnumAliasInpObject>(testObjFieldEnumAliasInpEncoder.Factory)
      .AddEncoder<ItestObjFieldEnumAliasOutpObject>(testObjFieldEnumAliasOutpEncoder.Factory)
      .AddEncoder<ItestObjFieldEnumValueDualObject>(testObjFieldEnumValueDualEncoder.Factory)
      .AddEncoder<ItestObjFieldEnumValueInpObject>(testObjFieldEnumValueInpEncoder.Factory)
      .AddEncoder<ItestObjFieldEnumValueOutpObject>(testObjFieldEnumValueOutpEncoder.Factory)
      .AddEncoder<ItestObjFieldTypeAliasDualObject>(testObjFieldTypeAliasDualEncoder.Factory)
      .AddEncoder<ItestObjFieldTypeAliasInpObject>(testObjFieldTypeAliasInpEncoder.Factory)
      .AddEncoder<ItestObjFieldTypeAliasOutpObject>(testObjFieldTypeAliasOutpEncoder.Factory)
      .AddEncoder<ItestObjPrntDualObject>(testObjPrntDualEncoder.Factory)
      .AddEncoder<ItestRefObjPrntDualObject>(testRefObjPrntDualEncoder.Factory)
      .AddEncoder<ItestObjPrntInpObject>(testObjPrntInpEncoder.Factory)
      .AddEncoder<ItestRefObjPrntInpObject>(testRefObjPrntInpEncoder.Factory)
      .AddEncoder<ItestObjPrntOutpObject>(testObjPrntOutpEncoder.Factory)
      .AddEncoder<ItestRefObjPrntOutpObject>(testRefObjPrntOutpEncoder.Factory)
      .AddEncoder<ItestOpObject>(testOpEncoder.Factory)
      .AddEncoder<ItestOutpFieldParamObject>(testOutpFieldParamEncoder.Factory)
      .AddEncoder<ItestOutpFieldParam1Object>(testOutpFieldParam1Encoder.Factory)
      .AddEncoder<ItestOutpFieldParam2Object>(testOutpFieldParam2Encoder.Factory)
      .AddEncoder<ItestFldOutpFieldParamObject>(testFldOutpFieldParamEncoder.Factory)
      .AddEncoder<ItestUnionAlias>(testUnionAliasEncoder.Factory)
      .AddEncoder<ItestUnionDiff>(testUnionDiffEncoder.Factory)
      .AddEncoder<ItestUnionSame>(testUnionSameEncoder.Factory)
      .AddEncoder<ItestUnionSamePrnt>(testUnionSamePrntEncoder.Factory)
      .AddEncoder<ItestPrntUnionSamePrnt>(testPrntUnionSamePrntEncoder.Factory);
}
