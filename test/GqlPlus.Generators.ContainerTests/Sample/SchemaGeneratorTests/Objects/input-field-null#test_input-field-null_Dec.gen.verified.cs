//HintName: test_input-field-null_Dec.gen.cs
// Generated from {CurrentDirectory}input-field-null.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_input_field_null;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testInpFieldNullDecoder : NullDecoder<ItestInpFieldNullObject>
{
  public ItestFldInpFieldNull? Field { get; set; } = default!;

  internal static testInpFieldNullDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldInpFieldNullDecoder : NullDecoder<ItestFldInpFieldNullObject>
{

  internal static testFldInpFieldNullDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_input_field_nullDecoders
{
  public static IDecoderRepositoryBuilder Addtest_input_field_nullDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestInpFieldNullObject>(testInpFieldNullDecoder.Factory)
      .AddDecoder<ItestFldInpFieldNullObject>(testFldInpFieldNullDecoder.Factory);
}
