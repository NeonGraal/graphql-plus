//HintName: test_domain-bool-parent_Dec.gen.cs
// Generated from {CurrentDirectory}domain-bool-parent.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_domain_bool_parent;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDmnBoolPrntDecoder : NullDecoder<ItestDmnBoolPrnt>
{

  internal static testDmnBoolPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testPrntDmnBoolPrntDecoder : NullDecoder<ItestPrntDmnBoolPrnt>
{

  internal static testPrntDmnBoolPrntDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_domain_bool_parentDecoders
{
  public static IDecoderRepositoryBuilder Addtest_domain_bool_parentDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDmnBoolPrnt>(testDmnBoolPrntDecoder.Factory)
      .AddDecoder<ItestPrntDmnBoolPrnt>(testPrntDmnBoolPrntDecoder.Factory);
}
