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
	/// CapitalShipSubsystemsInfo, declared in Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | Homogeneous | ValueType in Incom.<br/>
	/// </remarks>
	public interface ICapitalShipSubsystemsInfo
	{
		/// <remarks>
		/// WeaponSubsystemsInfo: 'CapitalShipWeaponSubsystemsInfo' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { NumWeaponSubsystems: 0, NumEnabled: 0, NumDisabled: 0, NumDestroyed: 0 } in Incom.<br/>
		/// </remarks>
		ICapitalShipWeaponSubsystemsInfo WeaponSubsystemsInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EngineSubsystemInfo: 'CapitalShipEngineSubsystemInfo' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { SubsystemHealthNormalized: 0.0, HasEngineSubsystem: false, IsEnabled: false, IsDisabled: false, IsDestroyed: false } in Incom.<br/>
		/// </remarks>
		ICapitalShipEngineSubsystemInfo EngineSubsystemInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ShieldSubsystemInfo: 'CapitalShipShieldSubsystemInfo' in Incom.<br/>
		/// Flags: Blittable | Homogeneous in Incom.<br/>
		/// Default: { SubsystemHealthNormalized: 0.0, HasShieldSubsystem: false, IsEnabled: false, IsDisabled: false, IsDestroyed: false } in Incom.<br/>
		/// </remarks>
		ICapitalShipShieldSubsystemInfo ShieldSubsystemInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
