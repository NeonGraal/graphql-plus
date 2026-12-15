//HintName: test_field-type-descr+Input_Dec.gen.cs
// Generated from {CurrentDirectory}field-type-descr+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_type_descr_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldTypeDescrInpDecoder : NullDecoder<ItestFieldTypeDescrInpObject>
{
  public decimal Field { get; set; } = default!;

  internal static testFieldTypeDescrInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_type_descr_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_type_descr_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldTypeDescrInpObject>(testFieldTypeDescrInpDecoder.Factory);
}
