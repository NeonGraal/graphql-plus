//HintName: test_-Object_Dec.gen.cs
// Generated from {CurrentDirectory}-Object.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp__Object;

[GeneratedCode("GqlPlus Generator", "0.4.1")]
internal class test_ObjectKindDecoder : NullDecoder<Itest_ObjectKind>
{

  internal static test_ObjectKindDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus Generator", "0.4.1")]
public static class test__ObjectDecoders
{
  public static IDecoderRepositoryBuilder Addtest__ObjectDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<Itest_ObjectKind>(test_ObjectKindDecoder.Factory);
}
