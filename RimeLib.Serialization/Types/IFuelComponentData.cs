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
	/// FuelComponentData, declared in Casablanca, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston.<br/>
	/// </remarks>
	public interface IFuelComponentData :
		IGameComponentData
	{
		/// <summary>
		/// The type of FuelComponentData.FuelConsumptionCurve, which differs between games.
		/// </summary>
		/// <remarks>
		/// IAudioCurve: 'AudioCurve' from Casablanca.<br/>
		/// IFloatCurve?: 'FloatCurve' from Kingston.<br/>
		/// </remarks>
		public union FuelConsumptionCurveUnion(IAudioCurve, IFloatCurve?);

		/// <remarks>
		/// InitialFuel: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1000.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float InitialFuel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxFuel: 'Float32' in Casablanca, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston.<br/>
		/// Default: 1000.0 in Casablanca, Kingston.<br/>
		/// </remarks>
		float MaxFuel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RPM: 'Float32' in Casablanca.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca.<br/>
		/// Default: 0.0 in Casablanca.<br/>
		/// </remarks>
		float RPM
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FuelConsumptionCurve: 'AudioCurve' in Casablanca, 'FloatCurve' in Kingston.<br/>
		/// Flags: none in Casablanca, Kingston.<br/>
		/// Default: { Points: null, CurveType: 0 } in Casablanca.<br/>
		/// </remarks>
		FuelConsumptionCurveUnion FuelConsumptionCurve
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Rpm: 'Float32' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 0.0 in Kingston.<br/>
		/// </remarks>
		float Rpm
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
