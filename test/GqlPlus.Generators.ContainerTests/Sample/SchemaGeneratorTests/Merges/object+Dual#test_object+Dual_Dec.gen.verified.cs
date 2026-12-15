//HintName: test_object+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}object+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjDualDecoder : NullDecoder<ItestObjDualObject>
{

  internal static testObjDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_object_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestObjDualObject>(testObjDualDecoder.Factory);
}
