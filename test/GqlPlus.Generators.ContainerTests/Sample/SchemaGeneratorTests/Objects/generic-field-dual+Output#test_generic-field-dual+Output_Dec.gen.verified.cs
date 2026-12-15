//HintName: test_generic-field-dual+Output_Dec.gen.cs
// Generated from {CurrentDirectory}generic-field-dual+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_field_dual_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testAltGnrcFieldDualOutpDecoder : NullDecoder<ItestAltGnrcFieldDualOutpObject>
{
  public decimal Alt { get; set; } = default!;

  internal static testAltGnrcFieldDualOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_field_dual_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_generic_field_dual_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestAltGnrcFieldDualOutpObject>(testAltGnrcFieldDualOutpDecoder.Factory);
}
