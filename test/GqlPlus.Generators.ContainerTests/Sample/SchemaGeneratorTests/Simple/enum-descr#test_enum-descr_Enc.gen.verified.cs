//HintName: test_enum-descr_Enc.gen.cs
// Generated from {CurrentDirectory}enum-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_enum_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDescrEncoder : IEncoder<testEnumDescr>
{
  public IGqlpValue Encode(testEnumDescr input)
    => input.EncodeEnum("EnumDescr");

  internal static testEnumDescrEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_enum_descrEncoders
{
  public static IEncoderRepositoryBuilder Addtest_enum_descrEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<testEnumDescr>(testEnumDescrEncoder.Factory);
}
