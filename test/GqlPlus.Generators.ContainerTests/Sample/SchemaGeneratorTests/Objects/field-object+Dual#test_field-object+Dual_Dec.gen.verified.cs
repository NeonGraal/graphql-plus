//HintName: test_field-object+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}field-object+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_field_object_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFieldObjDualDecoder : NullDecoder<ItestFieldObjDualObject>
{
  public ItestFldFieldObjDual Field { get; set; } = default!;

  internal static testFieldObjDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldFieldObjDualDecoder : NullDecoder<ItestFldFieldObjDualObject>
{
  public decimal Field { get; set; } = default!;

  internal static testFldFieldObjDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_field_object_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_field_object_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestFieldObjDualObject>(testFieldObjDualDecoder.Factory)
      .AddDecoder<ItestFldFieldObjDualObject>(testFldFieldObjDualDecoder.Factory);
}
