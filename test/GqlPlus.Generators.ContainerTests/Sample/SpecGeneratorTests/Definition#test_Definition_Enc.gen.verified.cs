//HintName: test_Definition_Enc.gen.cs
// Generated from {CurrentDirectory}Definition.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Definition;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class boolEncoder : IEncoder<bool>
{
  public IGqlpValue Encode(bool input)
    => input.EncodeEnum("Boolean");

  internal static boolEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class GqlpNullEncoder : IEncoder<GqlpNull>
{
  public IGqlpValue Encode(GqlpNull input)
    => input.EncodeEnum("Null");

  internal static GqlpNullEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class GqlpUnitEncoder : IEncoder<GqlpUnit>
{
  public IGqlpValue Encode(GqlpUnit input)
    => input.EncodeEnum("Unit");

  internal static GqlpUnitEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class voidEncoder : IEncoder<void>
{
  public IGqlpValue Encode(void input)
    => input.EncodeEnum("Void");

  internal static voidEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class decimalEncoder : IEncoder<decimal>
{
  public IGqlpValue Encode(decimal input)
    => input.Value!.Encode();

  internal static decimalEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class stringEncoder : IEncoder<string>
{
  public IGqlpValue Encode(string input)
    => input.Value!.Encode();

  internal static stringEncoder Factory(IEncoderRepository _) => new();
}

internal class test_BasicEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_Basic>
{
  private readonly Encoder<bool> _boolean = encoders.EncoderFor<bool>();
  private readonly Encoder<decimal> _number = encoders.EncoderFor<decimal>();
  private readonly Encoder<string> _string = encoders.EncoderFor<string>();
  private readonly Encoder<GqlpUnit> _unit = encoders.EncoderFor<GqlpUnit>();
  public IGqlpValue Encode(Itest_Basic input)
    => input.HasA<bool>() ? _boolean.Encode(input.AsA<bool>())
     : input.HasA<decimal>() ? _number.Encode(input.AsA<decimal>())
     : input.HasA<string>() ? _string.Encode(input.AsA<string>())
     : input.HasA<GqlpUnit>() ? _unit.Encode(input.AsA<GqlpUnit>())
     : new GqlpUnit();

  internal static test_BasicEncoder Factory(IEncoderRepository r) => new(r);
}

internal class test_InternalEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_Internal>
{
  private readonly Encoder<GqlpNull> _null = encoders.EncoderFor<GqlpNull>();
  private readonly Encoder<void> _void = encoders.EncoderFor<void>();
  public IGqlpValue Encode(Itest_Internal input)
    => input.HasA<GqlpNull>() ? _null.Encode(input.AsA<GqlpNull>())
     : input.HasA<void>() ? _void.Encode(input.AsA<void>())
     : new GqlpUnit();

  internal static test_InternalEncoder Factory(IEncoderRepository r) => new(r);
}

internal class test_KeyEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_Key>
{
  private readonly Encoder<Itest_Basic> __basic = encoders.EncoderFor<Itest_Basic>();
  private readonly Encoder<Itest_Internal> __internal = encoders.EncoderFor<Itest_Internal>();
  private readonly Encoder<Itest_Simple> __simple = encoders.EncoderFor<Itest_Simple>();
  public IGqlpValue Encode(Itest_Key input)
    => input.HasA<Itest_Basic>() ? __basic.Encode(input.AsA<Itest_Basic>())
     : input.HasA<Itest_Internal>() ? __internal.Encode(input.AsA<Itest_Internal>())
     : input.HasA<Itest_Simple>() ? __simple.Encode(input.AsA<Itest_Simple>())
     : new GqlpUnit();

  internal static test_KeyEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ObjectEncoder : IEncoder<Itest_ObjectObject>
{
  public IGqlpValue Encode(Itest_ObjectObject input)
    => new GqlpUnit();

  internal static test_ObjectEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DomainEncoder : IEncoder<Itest_Domain>
{
  public IGqlpValue Encode(Itest_Domain input)
    => new GqlpUnit();

  internal static test_DomainEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_DualEncoder : IEncoder<Itest_DualObject>
{
  public IGqlpValue Encode(Itest_DualObject input)
    => new GqlpUnit();

  internal static test_DualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_EnumEncoder : IEncoder<Itest_Enum>
{
  public IGqlpValue Encode(Itest_Enum input)
    => new GqlpUnit();

  internal static test_EnumEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_InputEncoder : IEncoder<Itest_InputObject>
{
  public IGqlpValue Encode(Itest_InputObject input)
    => new GqlpUnit();

  internal static test_InputEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OutputEncoder : IEncoder<Itest_OutputObject>
{
  public IGqlpValue Encode(Itest_OutputObject input)
    => new GqlpUnit();

  internal static test_OutputEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_UnionEncoder : IEncoder<Itest_Union>
{
  public IGqlpValue Encode(Itest_Union input)
    => new GqlpUnit();

  internal static test_UnionEncoder Factory(IEncoderRepository _) => new();
}

internal class test_SimpleEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_Simple>
{
  private readonly Encoder<Itest_Enum> __enum = encoders.EncoderFor<Itest_Enum>();
  private readonly Encoder<Itest_Domain> __domain = encoders.EncoderFor<Itest_Domain>();
  private readonly Encoder<Itest_Union> __union = encoders.EncoderFor<Itest_Union>();
  public IGqlpValue Encode(Itest_Simple input)
    => input.HasA<Itest_Enum>() ? __enum.Encode(input.AsA<Itest_Enum>())
     : input.HasA<Itest_Domain>() ? __domain.Encode(input.AsA<Itest_Domain>())
     : input.HasA<Itest_Union>() ? __union.Encode(input.AsA<Itest_Union>())
     : new GqlpUnit();

  internal static test_SimpleEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_DefinitionEncoders
{
  public static IEncoderRepositoryBuilder Addtest_DefinitionEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<bool>(boolEncoder.Factory)
      .AddEncoder<GqlpNull>(GqlpNullEncoder.Factory)
      .AddEncoder<GqlpUnit>(GqlpUnitEncoder.Factory)
      .AddEncoder<void>(voidEncoder.Factory)
      .AddEncoder<decimal>(decimalEncoder.Factory)
      .AddEncoder<string>(stringEncoder.Factory)
      .AddEncoder<Itest_Basic>(test_BasicEncoder.Factory)
      .AddEncoder<Itest_Internal>(test_InternalEncoder.Factory)
      .AddEncoder<Itest_Key>(test_KeyEncoder.Factory)
      .AddEncoder<Itest_ObjectObject>(test_ObjectEncoder.Factory)
      .AddEncoder<Itest_Domain>(test_DomainEncoder.Factory)
      .AddEncoder<Itest_DualObject>(test_DualEncoder.Factory)
      .AddEncoder<Itest_Enum>(test_EnumEncoder.Factory)
      .AddEncoder<Itest_InputObject>(test_InputEncoder.Factory)
      .AddEncoder<Itest_OutputObject>(test_OutputEncoder.Factory)
      .AddEncoder<Itest_Union>(test_UnionEncoder.Factory)
      .AddEncoder<Itest_Simple>(test_SimpleEncoder.Factory);
}
