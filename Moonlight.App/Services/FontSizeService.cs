namespace Moonlight.App.Services;

public sealed class FontSizeService
{
	private const string FontScalePreferenceKey = "font-scale";
	private static readonly int[] BaseFontSizes = [10, 14, 15, 16, 17, 18, 20, 21, 24, 28, 32];
	private ResourceDictionary? _resources;

	public FontSizeService()
	{
		Scale = Math.Clamp(Preferences.Default.Get(FontScalePreferenceKey, 1.0), 0.8, 1.5);
	}

	public double Scale { get; private set; }

	public void Apply(ResourceDictionary resources)
	{
		_resources = resources;
		foreach (var baseFontSize in BaseFontSizes)
		{
			_resources[$"FontSize{baseFontSize}"] = baseFontSize * Scale;
		}
	}

	public void SetScale(double scale)
	{
		Scale = Math.Clamp(scale, 0.8, 1.5);
		Preferences.Default.Set(FontScalePreferenceKey, Scale);

		if (_resources is null)
		{
			throw new InvalidOperationException("Font size resources have not been initialized.");
		}

		Apply(_resources);
	}
}
