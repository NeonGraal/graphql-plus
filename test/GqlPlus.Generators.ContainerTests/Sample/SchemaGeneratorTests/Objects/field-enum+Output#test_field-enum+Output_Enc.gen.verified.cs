//HintName: test_field-enum+Output_Enc.gen.cs
// Generated from {CurrentDirectory}field-enum+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_enum_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldEnumOutpEncoder : IEncoder<ItestFieldEnumOutpObject>
{
  public IGqlpValue Encode(ItestFieldEnumOutpObject input)
    => new GqlpUnit()
      .AddEnum("field", input.Field);

  internal static testFieldEnumOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumFieldEnumOutpEncoder : IEncoder<testEnumFieldEnumOutp>
{
  public IGqlpValue Encode(testEnumFieldEnumOutp input)
    => input.EncodeEnum("EnumFieldEnumOutp");

  internal static testEnumFieldEnumOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_enum_OutputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_field_enum_OutputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestFieldEnumOutpObject>(testFieldEnumOutpEncoder.Factory)
      .AddEncoder<testEnumFieldEnumOutp>(testEnumFieldEnumOutpEncoder.Factory);
}
