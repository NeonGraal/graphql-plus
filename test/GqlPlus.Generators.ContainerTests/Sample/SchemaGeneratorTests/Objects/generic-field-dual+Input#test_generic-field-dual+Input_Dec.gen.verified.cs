//HintName: test_generic-field-dual+Input_Dec.gen.cs
// Generated from {CurrentDirectory}generic-field-dual+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_dual_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testGnrcFieldDualInpDecoder : NullDecoder<ItestGnrcFieldDualInpObject>
{
  public ItestRefGnrcFieldDualInp<ItestAltGnrcFieldDualInp> Field { get; set; } = default!;

  internal static testGnrcFieldDualInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testRefGnrcFieldDualInpDecoder<TRef>
{
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltGnrcFieldDualInpDecoder : NullDecoder<ItestAltGnrcFieldDualInpObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltGnrcFieldDualInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_field_dual_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_generic_field_dual_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestGnrcFieldDualInpObject>(testGnrcFieldDualInpDecoder.Factory)
      .AddDecoder<ItestAltGnrcFieldDualInpObject>(testAltGnrcFieldDualInpDecoder.Factory);
}
