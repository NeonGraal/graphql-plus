//HintName: test_field-object+Input_Dec.gen.cs
// Generated from {CurrentDirectory}field-object+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_object_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldObjInpDecoder : NullDecoder<ItestFieldObjInpObject>
{
  public ItestFldFieldObjInp Field { get; set; } = default!;

  internal static testFieldObjInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldFieldObjInpDecoder : NullDecoder<ItestFldFieldObjInpObject>
{
  public decimal Field { get; set; } = default!;

  internal static testFldFieldObjInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_object_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_object_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldObjInpObject>(testFieldObjInpDecoder.Factory)
      .AddDecoder<ItestFldFieldObjInpObject>(testFldFieldObjInpDecoder.Factory);
}
