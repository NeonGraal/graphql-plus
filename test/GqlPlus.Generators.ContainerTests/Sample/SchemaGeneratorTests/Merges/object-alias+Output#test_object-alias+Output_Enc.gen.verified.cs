//HintName: test_object-alias+Output_Enc.gen.cs
// Generated from {CurrentDirectory}object-alias+Output.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_alias_Output;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjAliasOutpEncoder : IEncoder<ItestObjAliasOutpObject>
{
  public IGqlpValue Encode(ItestObjAliasOutpObject input)
    => new GqlpUnit();

  internal static testObjAliasOutpEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_alias_OutputEncoders
{
  public static IEncoderRepositoryBuilder Addtest_object_alias_OutputEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestObjAliasOutpObject>(testObjAliasOutpEncoder.Factory);
}
