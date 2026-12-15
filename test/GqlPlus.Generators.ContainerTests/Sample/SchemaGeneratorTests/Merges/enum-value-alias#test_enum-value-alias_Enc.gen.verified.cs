//HintName: test_enum-value-alias_Enc.gen.cs
// Generated from {CurrentDirectory}enum-value-alias.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_enum_value_alias;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testEnumValueAliasEncoder : IEncoder<testEnumValueAlias>
{
  public IGqlpValue Encode(testEnumValueAlias input)
    => input.EncodeEnum("EnumValueAlias");

  internal static testEnumValueAliasEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_enum_value_aliasEncoders
{
  public static IEncoderRepositoryBuilder Addtest_enum_value_aliasEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<testEnumValueAlias>(testEnumValueAliasEncoder.Factory);
}
