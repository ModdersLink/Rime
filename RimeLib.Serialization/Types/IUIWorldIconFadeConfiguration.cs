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
	/// UIWorldIconFadeConfiguration, declared in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Casablanca, Kingston, Blittable | ValueType in Havana, PVZGW1, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IUIWorldIconFadeConfiguration
	{
		/// <remarks>
		/// ZoneFadeValues: 'UIWorldIconZoneFloats' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 } in Casablanca, Havana, PVZGW1, Tunguska, Warsaw, { Far: 1.0, Interaction: 1.0, Critical: 1.0, Close: 1.0 } in Kingston.<br/>
		/// </remarks>
		IUIWorldIconZoneFloats ZoneFadeValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ZoneLookAtFadeValues: 'UIWorldIconZoneFloats' in Casablanca, Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous in Casablanca, Blittable in Havana, Kingston, PVZGW1, Tunguska, Warsaw.<br/>
		/// Default: { Interaction: 1.0, Critical: 1.0, Close: 1.0, Far: 1.0 } in Casablanca, Havana, PVZGW1, Tunguska, Warsaw, { Far: 1.0, Interaction: 1.0, Critical: 1.0, Close: 1.0 } in Kingston.<br/>
		/// </remarks>
		IUIWorldIconZoneFloats ZoneLookAtFadeValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurveFadeValues: 'FloatCurve' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IFloatCurve? CurveFadeValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurveLookAtFadeValues: 'FloatCurve' in Casablanca, Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// </remarks>
		IFloatCurve? CurveLookAtFadeValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverrideZoneScaling: 'Boolean' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: false in Casablanca, Kingston.<br/>
		/// </remarks>
		bool OverrideZoneScaling
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
