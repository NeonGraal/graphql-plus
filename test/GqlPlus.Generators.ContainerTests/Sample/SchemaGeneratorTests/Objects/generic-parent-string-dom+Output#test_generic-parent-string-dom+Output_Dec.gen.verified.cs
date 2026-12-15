//HintName: test_generic-parent-string-dom+Output_Dec.gen.cs
// Generated from {CurrentDirectory}generic-parent-string-dom+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_string_dom_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testDomGnrcPrntStrDomOutpDecoder : NullDecoder<ItestDomGnrcPrntStrDomOutp>
{

  internal static testDomGnrcPrntStrDomOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_parent_string_dom_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_generic_parent_string_dom_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestDomGnrcPrntStrDomOutp>(testDomGnrcPrntStrDomOutpDecoder.Factory);
}
