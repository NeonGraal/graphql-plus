//HintName: test_domain-boolean_Dec.gen.cs
// Generated from {CurrentDirectory}domain-boolean.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_boolean;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnBoolDecoder : NullDecoder<ItestDmnBool>
{

  internal static testDmnBoolDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_booleanDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_booleanDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnBool>(testDmnBoolDecoder.Factory);
}
