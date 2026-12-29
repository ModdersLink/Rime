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
	/// GolfEventSyncedVec3EntityData, declared in FC25, FC26, Madden25, Madden26, Talladega.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26, Madden25, Madden26, Talladega.<br/>
	/// </remarks>
	public interface IGolfEventSyncedVec3EntityData :
		IGolfEventSyncedPropertyEntityData
	{
		/// <remarks>
		/// In: 'Vec3' in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Madden25, Talladega, Blittable in FC26, Madden26.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in FC25, FC26, Madden25, Madden26, Talladega.<br/>
		/// </remarks>
		IVec3 In
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
