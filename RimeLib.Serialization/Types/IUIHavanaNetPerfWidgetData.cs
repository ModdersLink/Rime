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
	/// UIHavanaNetPerfWidgetData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IUIHavanaNetPerfWidgetData :
		IBFUIWidgetEntityData
	{
		/// <remarks>
		/// BackgroundColor: 'UIElementColor' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana.<br/>
		/// </remarks>
		IUIElementColor BackgroundColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CriticalValueColor: 'UIElementColor' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana.<br/>
		/// </remarks>
		IUIElementColor CriticalValueColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GraphProperties: 'NetPerfGraphProperties' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// Default: { GraphGridColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, GraphBorderColor: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" }, GraphMargin: 2.0, GraphNumHeightDividers: 9, GraphVertLineIntervals: 10.0 } in Havana.<br/>
		/// </remarks>
		INetPerfGraphProperties GraphProperties
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataSeries: 'NetPerfDataSeries[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<INetPerfDataSeries> DataSeries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DataColumns: 'NetPerfDataColumn[]' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IList<INetPerfDataColumn> DataColumns
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
