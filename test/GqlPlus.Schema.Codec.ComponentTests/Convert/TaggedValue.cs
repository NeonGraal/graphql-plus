using System.Text.Encodings.Web;

using Fluid;
using Fluid.Values;

namespace GqlPlus.Convert;

internal sealed class TaggedValue
  : FluidValue
{
  internal readonly string Tag;
  private readonly FluidValue _value;

  public TaggedValue(string tag, FluidValue value)
  {
    ArgumentNullException.ThrowIfNull(value);

    Tag = tag;
    _value = value;
  }

  public override FluidValues Type => _value.Type;

  public override bool Equals(FluidValue other) => _value.Equals(other);

  public override ValueTask<bool> ContainsAsync(FluidValue value, TemplateContext context)
    => _value.ContainsAsync(value, context);

  public override IAsyncEnumerable<FluidValue> EnumerateAsync(TemplateContext context)
    => _value.EnumerateAsync(context);

  public override bool Equals(object? obj) => _value.Equals(obj);

  public override int GetHashCode() => _value.GetHashCode();

  public override ValueTask<FluidValue> GetIndexAsync(FluidValue index, TemplateContext context) => _value.GetIndexAsync(index, context);

  public override ValueTask<FluidValue> GetValueAsync(string name, TemplateContext context) => _value.GetValueAsync(name, context);

  public override bool IsNil() => _value.IsNil();

  public override bool ToBooleanValue(TemplateContext context) => _value.ToBooleanValue(context);

  public override decimal ToNumberValue(TemplateContext context) => _value.ToNumberValue(context);

  public override object ToObjectValue(TemplateContext context) => _value.ToObjectValue(context);

  public override string? ToString() => _value.ToString();

  public override string ToStringValue(TemplateContext context) => _value.ToStringValue(context);

  public override ValueTask WriteToAsync(IFluidOutput output, TextEncoder encoder, TemplateContext context)
    => _value.WriteToAsync(output, encoder, context);
}
