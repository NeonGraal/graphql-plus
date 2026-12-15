//HintName: test_generic-parent-param-parent+Input_Dec.gen.cs
// Generated from {CurrentDirectory}generic-parent-param-parent+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_parent_param_parent_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcPrntParamPrntInpDecoder : NullDecoder<ItestGnrcPrntParamPrntInpObject>
{

  internal static testGnrcPrntParamPrntInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefGnrcPrntParamPrntInpDecoder<TRef>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltGnrcPrntParamPrntInpDecoder : NullDecoder<ItestAltGnrcPrntParamPrntInpObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltGnrcPrntParamPrntInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_parent_param_parent_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_generic_parent_param_parent_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestGnrcPrntParamPrntInpObject>(testGnrcPrntParamPrntInpDecoder.Factory)
      .AddDecoder<ItestAltGnrcPrntParamPrntInpObject>(testAltGnrcPrntParamPrntInpDecoder.Factory);
}
