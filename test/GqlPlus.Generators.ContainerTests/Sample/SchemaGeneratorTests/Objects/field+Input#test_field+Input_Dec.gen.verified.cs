//HintName: test_field+Input_Dec.gen.cs
// Generated from {CurrentDirectory}field+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldInpDecoder : NullDecoder<ItestFieldInpObject>
{
  public string Field { get; set; } = default!;

  internal static testFieldInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldInpObject>(testFieldInpDecoder.Factory);
}
