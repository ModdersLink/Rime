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
	/// TargetingEntityData, declared in Genesis, Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Jupiter.<br/>
	/// </remarks>
	public interface ITargetingEntityData :
		IEntityData
	{
		/// <remarks>
		/// CanTarget: 'AllowedTargetsType' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: 2 in Genesis, Jupiter.<br/>
		/// </remarks>
		AllowedTargetsType CanTarget
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Genesis, Jupiter.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UpgradeLevels: 'UpgradableTargetingProperties[]' in Genesis, Jupiter.<br/>
		/// Flags: none in Genesis, Jupiter.<br/>
		/// </remarks>
		IList<IUpgradableTargetingProperties> UpgradeLevels
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IncrementTimerOnLosingLock: 'Boolean' in Genesis, Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Jupiter.<br/>
		/// Default: true in Genesis, Jupiter.<br/>
		/// </remarks>
		bool IncrementTimerOnLosingLock
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
