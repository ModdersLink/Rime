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
	/// WaterGlobalDynamicState, declared in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Blittable | Homogeneous | ValueType in PVZGW3, Roboto, Walrus.<br/>
	/// </remarks>
	public interface IWaterGlobalDynamicState
	{
		/// <summary>
		/// The type of WaterGlobalDynamicState.FieldFlagChanged0, which differs between games.
		/// </summary>
		/// <remarks>
		/// byte: 'UInt8' from Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// ushort: 'UInt16' from Glacier.<br/>
		/// </remarks>
		public union FieldFlagChanged0Union(byte, ushort);

		/// <remarks>
		/// WaterHeightSampleDebuggerSamplePosition: 'Vec3' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Excalibur, Morrison, PVZGW3, Roboto, Walrus, { X: 0.0, Y: 0.0, Z: 0.0 } in Glacier, Kingston.<br/>
		/// </remarks>
		IVec3 WaterHeightSampleDebuggerSamplePosition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CurrentTime: 'Float32' in Beyond, Excalibur, Glacier, Kingston, Morrison, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Excalibur, Glacier, Kingston, Morrison, Walrus.<br/>
		/// </remarks>
		float CurrentTime
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Ticks: 'UInt32' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		uint Ticks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeltaTicks: 'UInt32' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		uint DeltaTicks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TickFrequency: 'UInt32' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		uint TickFrequency
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterHeightSampleDebuggerSamplePositionHeight: 'Float32' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: 0.0 in Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		float WaterHeightSampleDebuggerSamplePositionHeight
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterHeightSampleDebuggerLockPositionEnabled: 'Boolean' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		bool WaterHeightSampleDebuggerLockPositionEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WaterHeightSampleDebuggerEnabled: 'Boolean' in Beyond, Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: false in Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		bool WaterHeightSampleDebuggerEnabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, 'UInt16' in Glacier.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Excalibur, Kingston, Morrison, PVZGW3, Roboto, Talladega, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Excalibur, Glacier, Kingston, Morrison, PVZGW3, Roboto, Walrus.<br/>
		/// </remarks>
		FieldFlagChanged0Union FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ResetId: 'UInt32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		uint ResetId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
