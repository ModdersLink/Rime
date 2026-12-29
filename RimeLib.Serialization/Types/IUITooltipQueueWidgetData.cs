///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// UITooltipQueueWidgetData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IUITooltipQueueWidgetData :
		IUIWidgetEntityData
	{
		/// <remarks>
		/// VerticalOffset: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 32.0 in Havana.<br/>
		/// </remarks>
		float VerticalOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BackgroundInfo: 'TooltipQueueBackgroundInfo' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { StripesColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, ElementName: "", StripesStyle: null, FillStyle: null, OutlineStyle: null } in Havana.<br/>
		/// </remarks>
		ITooltipQueueBackgroundInfo BackgroundInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FadeDurationSec: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.25 in Havana.<br/>
		/// </remarks>
		float FadeDurationSec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SheenDurationSec: 'Float32' in Havana.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana.<br/>
		/// Default: 0.5 in Havana.<br/>
		/// </remarks>
		float SheenDurationSec
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SheenTextureId: 'CString' in Havana.<br/>
		/// Flags: LayoutImmutable in Havana.<br/>
		/// Default: "sheen_gradient" in Havana.<br/>
		/// </remarks>
		string SheenTextureId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TextInfo: 'TooltipQueueTextInfo' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { ElementName: "", FontStyle: null } in Havana.<br/>
		/// </remarks>
		ITooltipQueueTextInfo TextInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IconInfo: 'TooltipQueueIconInfo' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { ElementName: "" } in Havana.<br/>
		/// </remarks>
		ITooltipQueueIconInfo IconInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataSources: 'TooltipQueueDataSource[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<ITooltipQueueDataSource> DataSources
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
