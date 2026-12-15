//HintName: test_domain-enum-parent_Enc.gen.cs
// Generated from {CurrentDirectory}domain-enum-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumPrntEncoder : IEncoder<ItestDmnEnumPrnt>
{
  public IGqlpValue Encode(ItestDmnEnumPrnt input)
    => input.Value?.EncodeEnum("testEnumDmnEnumPrnt")!;

  internal static testDmnEnumPrntEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDmnEnumPrntEncoder : IEncoder<ItestPrntDmnEnumPrnt>
{
  public IGqlpValue Encode(ItestPrntDmnEnumPrnt input)
    => input.Value?.EncodeEnum("testEnumDmnEnumPrnt")!;

  internal static testPrntDmnEnumPrntEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDmnEnumPrntEncoder : IEncoder<testEnumDmnEnumPrnt>
{
  public IGqlpValue Encode(testEnumDmnEnumPrnt input)
    => input.EncodeEnum("EnumDmnEnumPrnt");

  internal static testEnumDmnEnumPrntEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_parentEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_enum_parentEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnEnumPrnt>(testDmnEnumPrntEncoder.Factory)
      .AddEncoder<ItestPrntDmnEnumPrnt>(testPrntDmnEnumPrntEncoder.Factory)
      .AddEncoder<testEnumDmnEnumPrnt>(testEnumDmnEnumPrntEncoder.Factory);
}
