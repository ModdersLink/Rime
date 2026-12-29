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
	/// AnimationConfigurationData, declared in MOHW, NFS12, Venice.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in MOHW, NFS12, Venice.<br/>
	/// </remarks>
	public interface IAnimationConfigurationData
	{
		/// <summary>
		/// The type of AnimationConfigurationData.WeaponOffsetModuleData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IWeaponOffsetData?: 'WeaponOffsetData' from NFS12, Venice.<br/>
		/// </remarks>
		public union WeaponOffsetModuleDataUnion(IDataContainer?, IWeaponOffsetData?);

		/// <summary>
		/// The type of AnimationConfigurationData.WeaponSpeedModuleData, which differs between games.
		/// </summary>
		/// <remarks>
		/// IDataContainer?: 'DataContainer' from MOHW.<br/>
		/// IWeaponSpeedData?: 'WeaponSpeedData' from NFS12, Venice.<br/>
		/// </remarks>
		public union WeaponSpeedModuleDataUnion(IDataContainer?, IWeaponSpeedData?);

		/// <remarks>
		/// ShootModuleData: 'AnimationConfigurationShootModuleData' in MOHW, NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// Default: { TriggerDipAfterTime: 1.0, MinShootingWeight: 1.0, ShootingWeightStartTime: 0.0, MaxTimeVal: 3.0, ScaleReturnSpeed: 1.5 } in NFS12, { ZoomedKickbackFactor: 1.0 } in Venice.<br/>
		/// </remarks>
		IAnimationConfigurationShootModuleData ShootModuleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponOffsetModuleData: 'DataContainer' in MOHW, 'WeaponOffsetData' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		WeaponOffsetModuleDataUnion WeaponOffsetModuleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// WeaponSpeedModuleData: 'DataContainer' in MOHW, 'WeaponSpeedData' in NFS12, Venice.<br/>
		/// Flags: none in MOHW, NFS12, Venice.<br/>
		/// </remarks>
		WeaponSpeedModuleDataUnion WeaponSpeedModuleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SupportedShootingData: 'AnimationConfigurationSupportedShootingModuleData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IAnimationConfigurationSupportedShootingModuleData? SupportedShootingData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReloadModuleData: 'AnimationConfigurationReloadModuleData' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// </remarks>
		IAnimationConfigurationReloadModuleData? ReloadModuleData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
