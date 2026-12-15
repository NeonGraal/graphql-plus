//HintName: test_object-field-type-alias+Dual_Enc.gen.cs
// Generated from {CurrentDirectory}object-field-type-alias+Dual.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_object_field_type_alias_Dual;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class testObjFieldTypeAliasDualEncoder : IEncoder<ItestObjFieldTypeAliasDualObject>
{
  public IGqlpValue Encode(ItestObjFieldTypeAliasDualObject input)
    => new GqlpUnit()
      .Add("field", input.Field.Encode());

  internal static testObjFieldTypeAliasDualEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_object_field_type_alias_DualEncoders
{
  public static IEncoderRepositoryBuilder Addtest_object_field_type_alias_DualEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<ItestObjFieldTypeAliasDualObject>(testObjFieldTypeAliasDualEncoder.Factory);
}
