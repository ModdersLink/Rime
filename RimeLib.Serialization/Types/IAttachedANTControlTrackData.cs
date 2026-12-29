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
	/// AttachedANTControlTrackData, declared in Havana.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Havana.<br/>
	/// </remarks>
	public interface IAttachedANTControlTrackData :
		IANTControlTrackData
	{
		/// <remarks>
		/// AttachEntity: 'GameObjectData' in Havana.<br/>
		/// Flags: none in Havana.<br/>
		/// </remarks>
		IGameObjectData? AttachEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AttachOffset: 'LinearTransform' in Havana.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Havana.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Havana.<br/>
		/// </remarks>
		ILinearTransform AttachOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
