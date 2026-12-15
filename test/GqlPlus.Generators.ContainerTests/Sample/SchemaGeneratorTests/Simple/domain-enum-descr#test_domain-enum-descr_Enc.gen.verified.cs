//HintName: test_domain-enum-descr_Enc.gen.cs
// Generated from {CurrentDirectory}domain-enum-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumDescrEncoder : IEncoder<ItestDmnEnumDescr>
{
  public IGqlpValue Encode(ItestDmnEnumDescr input)
    => input.Value?.EncodeEnum("testEnumDmnEnumDescr")!;

  internal static testDmnEnumDescrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDmnEnumDescrEncoder : IEncoder<testEnumDmnEnumDescr>
{
  public IGqlpValue Encode(testEnumDmnEnumDescr input)
    => input.EncodeEnum("EnumDmnEnumDescr");

  internal static testEnumDmnEnumDescrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_descrEncoders
{
  public static IEncoderRepositoryBuilder Addtest_domain_enum_descrEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestDmnEnumDescr>(testDmnEnumDescrEncoder.Factory)
      .AddEncoder<testEnumDmnEnumDescr>(testEnumDmnEnumDescrEncoder.Factory);
}
