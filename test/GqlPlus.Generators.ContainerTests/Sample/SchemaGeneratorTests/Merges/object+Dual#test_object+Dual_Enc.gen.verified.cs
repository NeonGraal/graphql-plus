//HintName: test_object+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}object+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjDualEncoder : IEncoder<ItestObjDualObject>
{
  public IGqlpValue Encode(ItestObjDualObject input)
    => new GqlpUnit();

  internal static testObjDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_object_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestObjDualObject>(testObjDualEncoder.Factory);
}
