//HintName: test_Enum_Dec.gen.cs
// Generated from {CurrentDirectory}Enum.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Enum;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_EnumLabelDecoder : NullDecoder<Itest_EnumLabelObject>
{
  public Itest_Name EnumType { get; set; } = default!;

  internal static test_EnumLabelDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_EnumDecoders
{
  public static IDecoderRepositoryBuilder Addtest_EnumDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<Itest_EnumLabelObject>(test_EnumLabelDecoder.Factory);
}
