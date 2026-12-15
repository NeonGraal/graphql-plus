//HintName: test_object-alias+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}object-alias+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alias_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAliasDualEncoder : IEncoder<ItestObjAliasDualObject>
{
  public IGqlpValue Encode(ItestObjAliasDualObject input)
    => new GqlpUnit();

  internal static testObjAliasDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_alias_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_object_alias_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestObjAliasDualObject>(testObjAliasDualEncoder.Factory);
}
