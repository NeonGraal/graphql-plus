//HintName: test_field-descr+Input_Dec.gen.cs
// Generated from {CurrentDirectory}field-descr+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldDescrInpDecoder : NullDecoder<ItestFieldDescrInpObject>
{
  public string Field { get; set; } = default!;

  internal static testFieldDescrInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_descr_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_descr_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldDescrInpObject>(testFieldDescrInpDecoder.Factory);
}
