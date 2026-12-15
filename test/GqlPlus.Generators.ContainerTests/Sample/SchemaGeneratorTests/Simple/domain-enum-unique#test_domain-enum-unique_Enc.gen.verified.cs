//HintName: test_domain-enum-unique_Enc.gen.cs
// Generated from {CurrentDirectory}domain-enum-unique.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_unique;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumUnqEncoder : IEncoder<ItestDmnEnumUnq>
{
  public IGqlpValue Encode(ItestDmnEnumUnq input)
    => input.Value?.EncodeEnum("DmnEnumUnq")!;

  internal static testDmnEnumUnqEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDmnEnumUnqEncoder : IEncoder<testEnumDmnEnumUnq>
{
  public IGqlpValue Encode(testEnumDmnEnumUnq input)
    => input.EncodeEnum("EnumDmnEnumUnq");

  internal static testEnumDmnEnumUnqEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDupDmnEnumUnqEncoder : IEncoder<testDupDmnEnumUnq>
{
  public IGqlpValue Encode(testDupDmnEnumUnq input)
    => input.EncodeEnum("DupDmnEnumUnq");

  internal static testDupDmnEnumUnqEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_uniqueEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_enum_uniqueEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnEnumUnq>(testDmnEnumUnqEncoder.Factory)
      .AddEncoder<testEnumDmnEnumUnq>(testEnumDmnEnumUnqEncoder.Factory)
      .AddEncoder<testDupDmnEnumUnq>(testDupDmnEnumUnqEncoder.Factory);
}
