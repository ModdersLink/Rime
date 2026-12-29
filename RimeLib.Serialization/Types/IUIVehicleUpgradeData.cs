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
	/// UIVehicleUpgradeData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface IUIVehicleUpgradeData :
		IAsset
	{
		/// <remarks>
		/// RaceVehicleBundleHash: 'BundleHash' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { Hash: 0 } in Jupiter.<br/>
		/// </remarks>
		IBundleHash RaceVehicleBundleHash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BaseUpgradeValues: 'UIVehicleUpgradeBaseValues' in Jupiter.<br/>
		/// Flags: Blittable in Jupiter.<br/>
		/// Default: { TopSpeed: 0.0, Acceleration: 0.0, Control: 0.0, Combat: 0.0, Health: 0.0 } in Jupiter.<br/>
		/// </remarks>
		IUIVehicleUpgradeBaseValues BaseUpgradeValues
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TopSpeedUpgrades: 'UIVehicleUpgradeValues[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<IUIVehicleUpgradeValues?> TopSpeedUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AccelerationUpgrades: 'UIVehicleUpgradeValues[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<IUIVehicleUpgradeValues?> AccelerationUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ControlUpgrades: 'UIVehicleUpgradeValues[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<IUIVehicleUpgradeValues?> ControlUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CombatUpgrades: 'UIVehicleUpgradeValues[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<IUIVehicleUpgradeValues?> CombatUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HealthUpgrades: 'UIVehicleUpgradeValues[]' in Jupiter.<br/>
		/// Flags: none in Jupiter.<br/>
		/// </remarks>
		IList<IUIVehicleUpgradeValues?> HealthUpgrades
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
