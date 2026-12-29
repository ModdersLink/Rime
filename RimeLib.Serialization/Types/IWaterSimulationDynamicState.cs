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
	/// WaterSimulationDynamicState, declared in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Blittable | Homogeneous | ValueType in Casablanca, PVZGW3, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IWaterSimulationDynamicState
	{
		/// <summary>
		/// The type of WaterSimulationDynamicState.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// byte: 'UInt8' from Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// ushort: 'UInt16' from Glacier.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(byte, ushort);

		/// <remarks>
		/// Choppiness: 'Float32' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: 1.0 in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		float Choppiness
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, 'UInt16' in Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Enable: 'Boolean' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool Enable
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EnableFoam: 'Boolean' in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Casablanca, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: true in Beyond, Casablanca, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// </remarks>
		bool EnableFoam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LargeWaveReduction: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 8.0 in Glacier.<br/>
		/// </remarks>
		float LargeWaveReduction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FoamHalfLife: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.5 in Glacier.<br/>
		/// </remarks>
		float FoamHalfLife
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FoamThreshold: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.5 in Glacier.<br/>
		/// </remarks>
		float FoamThreshold
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindAngle: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 10.0 in Glacier.<br/>
		/// </remarks>
		float WindAngle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WindSpeed: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 15.0 in Glacier.<br/>
		/// </remarks>
		float WindSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MinWavelength: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float MinWavelength
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FoamMaxValue: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1.0 in Glacier.<br/>
		/// </remarks>
		float FoamMaxValue
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaveAmplitude: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.1 in Glacier.<br/>
		/// </remarks>
		float WaveAmplitude
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
