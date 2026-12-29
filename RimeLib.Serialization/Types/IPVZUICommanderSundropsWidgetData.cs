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
	/// PVZUICommanderSundropsWidgetData, declared in PVZGW1, PVZGW2.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2.<br/>
	/// </remarks>
	public interface IPVZUICommanderSundropsWidgetData :
		IUIWidgetEntityData,
		IUILegacyWidgetEntityData
	{
		/// <remarks>
		/// VisualWidgetType: 'UIVisualWidgetType' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		UIVisualWidgetType VisualWidgetType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ManDownParams: 'SundropIconParam' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2.<br/>
		/// Default: { TimeToLive: -1.0, FallSpeed: 10.0 } in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		ISundropIconParam ManDownParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TickerParams: 'SundropIconParam' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable in PVZGW1, PVZGW2.<br/>
		/// Default: { TimeToLive: -1.0, FallSpeed: 10.0 } in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		ISundropIconParam TickerParams
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CollectAccelerationDuration: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 0.8 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float CollectAccelerationDuration
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// KinectExpansionRatio: 'Float32' in PVZGW1, PVZGW2.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2.<br/>
		/// Default: 1.0 in PVZGW1, PVZGW2.<br/>
		/// </remarks>
		float KinectExpansionRatio
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
