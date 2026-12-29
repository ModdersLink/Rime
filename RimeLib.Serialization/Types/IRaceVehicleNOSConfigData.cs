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
	/// RaceVehicleNOSConfigData, declared in Excalibur, Genesis, Jupiter, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Excalibur, Genesis, Jupiter, Roboto.<br/>
	/// </remarks>
	public interface IRaceVehicleNOSConfigData :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// FlowRate: 'Vec3[]' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IList<IVec3> FlowRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NOSUpgrades: 'RaceVehicleUpgradeConfigData[]' in Excalibur, Genesis, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Roboto.<br/>
		/// </remarks>
		IList<IRaceVehicleUpgradeConfigData?> NOSUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceVsSpeed: 'Vec3[]' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IList<IVec3> ForceVsSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceVsSpeedModifier: 'NosForceVsSpeedModifier' in Excalibur, Roboto.<br/>
		/// Flags: none in Excalibur, Roboto.<br/>
		/// </remarks>
		INosForceVsSpeedModifier? ForceVsSpeedModifier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RechargeRate: 'Vec3[]' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: none in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		IList<IVec3> RechargeRate
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Capacity: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 6.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float Capacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GripIncrease: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 0.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float GripIncrease
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BottleCountForUI: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 1 in Excalibur.<br/>
		/// </remarks>
		int BottleCountForUI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TorqueBoost: 'Float32' in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// Default: 30.0 in Excalibur, Genesis, Jupiter, Roboto.<br/>
		/// </remarks>
		float TorqueBoost
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HasInfiniteCapacity: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool HasInfiniteCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OneShotNOS: 'Boolean' in Excalibur, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur, Roboto.<br/>
		/// Default: false in Excalibur, Roboto.<br/>
		/// </remarks>
		bool OneShotNOS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfTanks: 'Int32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 1 in Roboto.<br/>
		/// </remarks>
		int NumberOfTanks
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxUpgradedCapacity: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 12.0 in Roboto.<br/>
		/// </remarks>
		float MaxUpgradedCapacity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CapacityInterpolationSpeed: 'Float32' in Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Roboto.<br/>
		/// Default: 0.5 in Roboto.<br/>
		/// </remarks>
		float CapacityInterpolationSpeed
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
