//HintName: test_enum-alias_Enc.gen.cs
// Generated from {CurrentDirectory}enum-alias.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_enum_alias;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumAliasEncoder : IEncoder<testEnumAlias>
{
  public IGqlpValue Encode(testEnumAlias input)
    => input.EncodeEnum("EnumAlias");

  internal static testEnumAliasEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_enum_aliasEncoders
{
  public static IEncoderRepositoryBuilder Addtest_enum_aliasEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<testEnumAlias>(testEnumAliasEncoder.Factory);
}
