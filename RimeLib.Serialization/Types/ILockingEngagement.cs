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
	/// LockingEngagement, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface ILockingEngagement
	{
		/// <remarks>
		/// Controller: 'LockingControllerWrt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILockingControllerWrt? Controller
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Target: 'LockingTargetInfo' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { LockingTargetComponent: null } in Glacier.<br/>
		/// </remarks>
		ILockingTargetInfo Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// LockingType: 'LockingTypeData' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		ILockingTypeData? LockingType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// amount: 'Float32' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0.0 in Glacier.<br/>
		/// </remarks>
		float amount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// State: 'LockState' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		LockState State
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
