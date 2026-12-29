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
	/// UINetGraphWidgetData, declared in Casablanca, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Tunguska.<br/>
	/// </remarks>
	public interface IUINetGraphWidgetData :
		IBFUIWidgetEntityData
	{
		/// <remarks>
		/// BackgroundColor: 'UIElementColor' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Casablanca, Tunguska.<br/>
		/// </remarks>
		IUIElementColor BackgroundColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphProperties: 'NetGraphProperties' in Casablanca, Tunguska.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Tunguska.<br/>
		/// Default: { GraphGridColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, GraphBorderColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, GraphNumHeightDividers: 9, GraphVertLineIntervals: 10.0 } in Casablanca, { GraphGridColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, GraphBorderColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, GraphMargin: 2.0, GraphNumHeightDividers: 9, GraphVertLineIntervals: 10.0 } in Tunguska.<br/>
		/// </remarks>
		INetGraphProperties GraphProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DamageLogProperties: 'NetGraphDamageLogProperties' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { HeaderBackgroundFillColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, FontColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 }, DamageLogColumnData: null, HeaderHeight: 27.0, HeaderFontStyle: null, ExtraPadding: 6.0, LineHeight: 27.0, FontStyle: null, Margin: 8.0 } in Casablanca.<br/>
		/// </remarks>
		INetGraphDamageLogProperties DamageLogProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProjectileDataProperties: 'NetGraphProjectileDataProperties' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// Default: { ClientFiredString: "", ClientHitString: "", ServerHitString: "", FontStyle: null, ColumnData: null, LineHeight: 27.0, Margin: 8.0 } in Casablanca.<br/>
		/// </remarks>
		INetGraphProjectileDataProperties ProjectileDataProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InfoTypeSettings: 'NetGraphInfoTypeSettings' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		INetGraphInfoTypeSettings? InfoTypeSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataSeries: 'NetGraphDataSeries[]' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IList<INetGraphDataSeries> DataSeries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriticalValueColor: 'UIElementColor' in Tunguska.<br/>
		/// Flags: Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor CriticalValueColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataColumns: 'NetGraphDataColumn[]' in Tunguska.<br/>
		/// Flags: none in Tunguska.<br/>
		/// </remarks>
		IList<INetGraphDataColumn> DataColumns
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
