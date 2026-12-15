//HintName: test_generic-value+Output_Dec.gen.cs
// Generated from {CurrentDirectory}generic-value+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_generic_value_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumGnrcValueOutpDecoder : NullDecoder<testEnumGnrcValueOutp>
{
  public string gnrcValueOutp { get; set; } = default!;

  internal static testEnumGnrcValueOutpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_generic_value_OutputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_generic_value_OutputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<testEnumGnrcValueOutp>(testEnumGnrcValueOutpDecoder.Factory);
}
