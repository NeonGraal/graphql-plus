//HintName: test_domain-enum-same_Dec.gen.cs
// Generated from {CurrentDirectory}domain-enum-same.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_enum_same;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnEnumSameDecoder : NullDecoder<ItestDmnEnumSame>
{

  internal static testDmnEnumSameDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_enum_sameDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_enum_sameDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnEnumSame>(testDmnEnumSameDecoder.Factory);
}
