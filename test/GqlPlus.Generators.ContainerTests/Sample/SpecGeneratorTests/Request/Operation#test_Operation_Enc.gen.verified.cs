//HintName: test_Operation_Enc.gen.cs
// Generated from {CurrentDirectory}Operation.graphql+
//   with GeneratorOption: BaseType: Class, BaseName: GqlpEncoderBase, GeneratorType: Enc
//   and ModelOption: BaseNamespace: Testing, TypePrefix: test, NamespaceIncludesBaseName: True

using GqlPlus.Structures;
using System.CodeDom.Compiler;
/*
*/

namespace GqlPlus.GeneratorTests.Gqlp_Operation;

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OperationEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OperationObject>
{
  private readonly Encoder<Itest_OpVariable> _itest_OpVariable = encoders.EncoderFor<Itest_OpVariable>();
  private readonly Encoder<Itest_OpDirective> _itest_OpDirective = encoders.EncoderFor<Itest_OpDirective>();
  private readonly Encoder<Itest_OpFragment> _itest_OpFragment = encoders.EncoderFor<Itest_OpFragment>();
  private readonly Encoder<Itest_OpResult> _itest_OpResult = encoders.EncoderFor<Itest_OpResult>();
  public IGqlpValue Encode(Itest_OperationObject input)
    => new GqlpUnit()
      .AddList("variables", input.Variables, _itest_OpVariable)
      .AddList("directives", input.Directives, _itest_OpDirective)
      .AddList("fragments", input.Fragments, _itest_OpFragment)
      .AddEncoded("result", input.Result, _itest_OpResult);

  internal static test_OperationEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_PathEncoder : IEncoder<Itest_Path>
{
  public IGqlpValue Encode(Itest_Path input)
    => input.Value!.Encode();

  internal static test_PathEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpDirectivesEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpDirectivesObject>
{
  private readonly Encoder<Itest_Identifier> _itest_Identifier = encoders.EncoderFor<Itest_Identifier>();
  private readonly Encoder<Itest_OpDirective> _itest_OpDirective = encoders.EncoderFor<Itest_OpDirective>();
  public IGqlpValue Encode(Itest_OpDirectivesObject input)
    => new GqlpUnit()
      .AddEncoded("name", input.Name, _itest_Identifier)
      .Add("description", input.Description.Encode())
      .AddList("directives", input.Directives, _itest_OpDirective);

  internal static test_OpDirectivesEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpVariableEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpVariableObject>
{
  private readonly Encoder<Itest_OpDirectivesObject> _itest_OpDirectives = encoders.EncoderFor<Itest_OpDirectivesObject>();
  private readonly Encoder<Itest_Identifier> _itest_Identifier = encoders.EncoderFor<Itest_Identifier>();
  private readonly Encoder<Itest_Modifiers> _itest_Modifiers = encoders.EncoderFor<Itest_Modifiers>();
  private readonly Encoder<GqlpValue> _gqlpValue = encoders.EncoderFor<GqlpValue>();
  public IGqlpValue Encode(Itest_OpVariableObject input)
    => _itest_OpDirectives.Encode(input)
      .AddEncoded("type", input.Type, _itest_Identifier)
      .AddList("modifiers", input.Modifiers, _itest_Modifiers)
      .AddEncoded("defaultValue", input.DefaultValue, _gqlpValue);

  internal static test_OpVariableEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpDirectiveEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpDirectiveObject>
{
  private readonly Encoder<Itest_Identifier> _itest_Identifier = encoders.EncoderFor<Itest_Identifier>();
  private readonly Encoder<Itest_OpArgument> _itest_OpArgument = encoders.EncoderFor<Itest_OpArgument>();
  public IGqlpValue Encode(Itest_OpDirectiveObject input)
    => new GqlpUnit()
      .AddEncoded("name", input.Name, _itest_Identifier)
      .AddEncoded("argument", input.Argument, _itest_OpArgument);

  internal static test_OpDirectiveEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpFragmentEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpFragmentObject>
{
  private readonly Encoder<Itest_OpDirectivesObject> _itest_OpDirectives = encoders.EncoderFor<Itest_OpDirectivesObject>();
  private readonly Encoder<Itest_Identifier> _itest_Identifier = encoders.EncoderFor<Itest_Identifier>();
  public IGqlpValue Encode(Itest_OpFragmentObject input)
    => _itest_OpDirectives.Encode(input)
      .AddEncoded("type", input.Type, _itest_Identifier);

  internal static test_OpFragmentEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpResultEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpResultObject>
{
  private readonly Encoder<Itest_Identifier> _itest_Identifier = encoders.EncoderFor<Itest_Identifier>();
  private readonly Encoder<Itest_OpArgument> _itest_OpArgument = encoders.EncoderFor<Itest_OpArgument>();
  public IGqlpValue Encode(Itest_OpResultObject input)
    => new GqlpUnit()
      .AddEncoded("domain", input.Domain, _itest_Identifier)
      .AddEncoded("argument", input.Argument, _itest_OpArgument);

  internal static test_OpResultEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpArgumentEncoder : IEncoder<Itest_OpArgumentObject>
{
  public IGqlpValue Encode(Itest_OpArgumentObject input)
    => new GqlpUnit();

  internal static test_OpArgumentEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpArgValueEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpArgValueObject>
{
  private readonly Encoder<Itest_Identifier> _itest_Identifier = encoders.EncoderFor<Itest_Identifier>();
  public IGqlpValue Encode(Itest_OpArgValueObject input)
    => new GqlpUnit()
      .AddEncoded("variable", input.Variable, _itest_Identifier);

  internal static test_OpArgValueEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpArgListEncoder : IEncoder<Itest_OpArgListObject>
{
  public IGqlpValue Encode(Itest_OpArgListObject input)
    => new GqlpUnit();

  internal static test_OpArgListEncoder Factory(IEncoderRepository _) => new();
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
internal class test_OpArgMapEncoder(
  IEncoderRepository encoders
) : IEncoder<Itest_OpArgMapObject>
{
  private readonly Encoder<Itest_OpArgValue> _itest_OpArgValue = encoders.EncoderFor<Itest_OpArgValue>();
  private readonly Encoder<Itest_Identifier> _itest_Identifier = encoders.EncoderFor<Itest_Identifier>();
  public IGqlpValue Encode(Itest_OpArgMapObject input)
    => new GqlpUnit()
      .AddEncoded("value", input.Value, _itest_OpArgValue)
      .AddEncoded("byVariable", input.ByVariable, _itest_Identifier);

  internal static test_OpArgMapEncoder Factory(IEncoderRepository r) => new(r);
}

[GeneratedCode("GqlPlus.Generators", "1.0.0")]
public static class test_OperationEncoders
{
  public static IEncoderRepositoryBuilder Addtest_OperationEncoders(this IEncoderRepositoryBuilder builder)
    => builder.ThrowIfNull()
      .AddEncoder<Itest_OperationObject>(test_OperationEncoder.Factory)
      .AddEncoder<Itest_Path>(test_PathEncoder.Factory)
      .AddEncoder<Itest_OpDirectivesObject>(test_OpDirectivesEncoder.Factory)
      .AddEncoder<Itest_OpVariableObject>(test_OpVariableEncoder.Factory)
      .AddEncoder<Itest_OpDirectiveObject>(test_OpDirectiveEncoder.Factory)
      .AddEncoder<Itest_OpFragmentObject>(test_OpFragmentEncoder.Factory)
      .AddEncoder<Itest_OpResultObject>(test_OpResultEncoder.Factory)
      .AddEncoder<Itest_OpArgumentObject>(test_OpArgumentEncoder.Factory)
      .AddEncoder<Itest_OpArgValueObject>(test_OpArgValueEncoder.Factory)
      .AddEncoder<Itest_OpArgListObject>(test_OpArgListEncoder.Factory)
      .AddEncoder<Itest_OpArgMapObject>(test_OpArgMapEncoder.Factory);
}
