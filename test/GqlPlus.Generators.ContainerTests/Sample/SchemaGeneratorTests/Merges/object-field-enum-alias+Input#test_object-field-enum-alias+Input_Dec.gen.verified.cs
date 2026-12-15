//HintName: test_object-field-enum-alias+Input_Dec.gen.cs
// Generated from {CurrentDirectory}object-field-enum-alias+Input.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_enum_alias_Input;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldEnumAliasInpDecoder : NullDecoder<ItestObjFieldEnumAliasInpObject>
{
  public bool Field { get; set; } = default!;

  internal static testObjFieldEnumAliasInpDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_field_enum_alias_InputDecoders
{
  public static IDecoderRepositoryBuilder Addtest_object_field_enum_alias_InputDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestObjFieldEnumAliasInpObject>(testObjFieldEnumAliasInpDecoder.Factory);
}
