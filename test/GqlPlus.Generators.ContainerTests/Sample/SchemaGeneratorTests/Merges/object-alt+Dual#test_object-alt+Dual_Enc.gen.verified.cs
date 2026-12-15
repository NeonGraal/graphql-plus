//HintName: test_object-alt+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}object-alt+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alt_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltDualEncoder : IEncoder<ItestObjAltDualObject>
{
  public IGqlpValue Encode(ItestObjAltDualObject input)
    => new GqlpUnit();

  internal static testObjAltDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAltDualTypeEncoder : IEncoder<ItestObjAltDualTypeObject>
{
  public IGqlpValue Encode(ItestObjAltDualTypeObject input)
    => new GqlpUnit();

  internal static testObjAltDualTypeEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_alt_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_object_alt_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestObjAltDualObject>(testObjAltDualEncoder.Factory)
      .AddEncoder<ItestObjAltDualTypeObject>(testObjAltDualTypeEncoder.Factory);
}
