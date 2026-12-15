//HintName: test_enum-descr_Dec.gen.cs
// Generated from {CurrentDirectory}enum-descr.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_enum_descr;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumDescrDecoder : NullDecoder<testEnumDescr>
{
  public string enumDescr { get; set; } = default!;

  internal static testEnumDescrDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_enum_descrDecoders
{
  public static IDecoderRepositoryBuilder Addtest_enum_descrDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumDescr>(testEnumDescrDecoder.Factory);
}
