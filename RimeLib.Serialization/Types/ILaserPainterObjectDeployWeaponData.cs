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
	/// LaserPainterObjectDeployWeaponData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ILaserPainterObjectDeployWeaponData :
		IObjectDeployWeaponData
	{
		/// <remarks>
		/// LockingControllerV2: 'WeaponLockingControllerV2Data' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IWeaponLockingControllerV2Data? LockingControllerV2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Affectors: 'LaserPainterAffectorInfo[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ILaserPainterAffectorInfo> Affectors
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// BlockingTargetingChannels: 'MotionMachineRequiredChannelValueData[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IMotionMachineRequiredChannelValueData?> BlockingTargetingChannels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockingController: 'LockingControllerData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILockingControllerData? LockingController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecondaryLockingController: 'LockingControllerData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILockingControllerData? SecondaryLockingController
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
