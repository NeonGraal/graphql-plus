//HintName: test_-Object_Dec.gen.cs
// Generated from {CurrentDirectory}-Object.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp__Object;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_ObjectKindDecoder : NullDecoder<Itest_ObjectKind>
{

  internal static test_ObjectKindDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test__ObjectDecoders
{
  public static IDecoderRepositoryBuilder Addtest__ObjectDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<Itest_ObjectKind>(test_ObjectKindDecoder.Factory);
}
