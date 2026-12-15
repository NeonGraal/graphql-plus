//HintName: test_object-field-enum-alias+Dual_Dec.gen.cs
// Generated from {CurrentDirectory}object-field-enum-alias+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpDecoderBase, GeneratorType: Dec
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_enum_alias_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldEnumAliasDualDecoder : NullDecoder<ItestObjFieldEnumAliasDualObject>
{
  public bool Field { get; set; } = default!;

  internal static testObjFieldEnumAliasDualDecoder Factory(IDecoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_field_enum_alias_DualDecoders
{
  public static IDecoderRepositoryBuilder Addtest_object_field_enum_alias_DualDecoders(this IDecoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddDecoder<ItestObjFieldEnumAliasDualObject>(testObjFieldEnumAliasDualDecoder.Factory);
}
