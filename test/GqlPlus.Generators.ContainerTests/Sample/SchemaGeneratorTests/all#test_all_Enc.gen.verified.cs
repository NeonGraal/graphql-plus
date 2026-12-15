//HintName: test_all_Enc.gen.cs
// Generated from {CurrentDirectory}all.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_all;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGuidEncoder : IEncoder<ItestGuid>
{
  public IGqlpValue Encode(ItestGuid input)
    => input.Value!.Encode();

  internal static testGuidEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testOneEncoder : IEncoder<testOne>
{
  public IGqlpValue Encode(testOne input)
    => input.EncodeEnum("One");

  internal static testOneEncoder Factory(IEncoderRepository _) => new();
}

internal class testManyEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestMany>
{
  private readonly Encoder<ItestGuid> _guid = encoders.EncoderFor<ItestGuid>();
  private readonly Encoder<decimal> _number = encoders.EncoderFor<decimal>();
  public IGqlpValue Encode(ItestMany input)
    => input.HasA<ItestGuid>() ? _guid.Encode(input.AsA<ItestGuid>())
     : input.HasA<decimal>() ? _number.Encode(input.AsA<decimal>())
     : new GqlpUnit();

  internal static testManyEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldEncoder : IEncoder<ItestFieldObject>
{
  public IGqlpValue Encode(ItestFieldObject input)
    => new GqlpUnit()
      .Add("strings", input.Strings.Encode());

  internal static testFieldEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testParamEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestParamObject>
{
  private readonly Encoder<ItestMany> _itestMany = encoders.EncoderFor<ItestMany>();
  public IGqlpValue Encode(ItestParamObject input)
    => new GqlpUnit()
      .AddEncoded("afterId", input.AfterId, _itestMany)
      .AddEncoded("beforeId", input.BeforeId, _itestMany);

  internal static testParamEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAllEncoder(
  IEncoderRepository encoders
) : IEncoder<ItestAllObject>
{
  private readonly Encoder<ItestField> _itestField = encoders.EncoderFor<ItestField>();
  public IGqlpValue Encode(ItestAllObject input)
    => new GqlpUnit()
      .AddEncoded("items", input.Items(), _itestField);

  internal static testAllEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_allEncoders
{
  public static IEncoderRepositoryBuilder Addtest_allEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestGuid>(testGuidEncoder.Factory)
      .AddEncoder<testOne>(testOneEncoder.Factory)
      .AddEncoder<ItestMany>(testManyEncoder.Factory)
      .AddEncoder<ItestFieldObject>(testFieldEncoder.Factory)
      .AddEncoder<ItestParamObject>(testParamEncoder.Factory)
      .AddEncoder<ItestAllObject>(testAllEncoder.Factory);
}
