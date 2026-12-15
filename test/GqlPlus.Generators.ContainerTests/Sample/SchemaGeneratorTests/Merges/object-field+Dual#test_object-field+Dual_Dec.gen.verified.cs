//HintName: test_object-field+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}object-field+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldDualDecoder : NullDecoder<ItestObjFieldDualObject>
{
  public ItestFldObjFieldDual Field { get; set; } = default!;

  internal static testObjFieldDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testFldObjFieldDualDecoder : NullDecoder<ItestFldObjFieldDualObject>
{

  internal static testFldObjFieldDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_field_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_object_field_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestObjFieldDualObject>(testObjFieldDualDecoder.Factory)
      .AddDecoder<ItestFldObjFieldDualObject>(testFldObjFieldDualDecoder.Factory);
}
