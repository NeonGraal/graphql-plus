//HintName: test_domain-boolean-same_Dec.gen.cs
// Generated from {CurrentDirectory}domain-boolean-same.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_boolean_same;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnBoolSameDecoder : NullDecoder<ItestDmnBoolSame>
{

  internal static testDmnBoolSameDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_boolean_sameDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_boolean_sameDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnBoolSame>(testDmnBoolSameDecoder.Factory);
}
