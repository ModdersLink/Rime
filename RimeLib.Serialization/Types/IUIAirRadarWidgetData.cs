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
	/// UIAirRadarWidgetData, declared in Havana, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUIAirRadarWidgetData :
		IBFUIWidgetEntityData
	{
		/// <remarks>
		/// SweepColor: 'UIElementColor' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: none in Havana, PVZGW1, Warsaw, Blittable in Tunguska.<br/>
		/// Default: { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0, PropertyName: "" } in Havana, PVZGW1, Warsaw, { Rgb: { x: 1.0, y: 1.0, z: 1.0 }, Alpha: 1.0 } in Tunguska.<br/>
		/// </remarks>
		IUIElementColor SweepColor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SweepTexture: 'CString' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: "" in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		string SweepTexture
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SweepSpeed: 'Float32' in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | LayoutImmutable in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: 0.5 in Havana, PVZGW1, Tunguska, Warsaw.<br/>
		/// </remarks>
		float SweepSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
