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
	/// TransformWithTeleport, declared in Dingo, Dingo_1.0.32.5, Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5, Glacier.<br/>
	/// </remarks>
	public interface ITransformWithTeleport :
		IEcsComponent
	{
		/// <remarks>
		/// Transform: 'TeleportableSqt' in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5, Glacier.<br/>
		/// Default: { Value: { Scale: { x: 1.0, y: 1.0, z: 1.0 }, Quaternion: { x: 0.0, y: 0.0, z: 0.0, w: 1.0 }, Translation: { x: 0.0, y: 0.0, z: 0.0 } }, PlacementCounter: 0, Teleported: false } in Dingo, { Value: { Scale: { X: 1.0, Y: 1.0, Z: 1.0 }, Quaternion: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, Translation: { X: 0.0, Y: 0.0, Z: 0.0 } }, PlacementCounter: 0, Teleported: false } in Dingo_1.0.32.5, { Value: { Scale: { X: 1.0, Y: 1.0, Z: 1.0 }, Quaternion: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, Translation: { X: 0.0, Y: 0.0, Z: 0.0 } }, PlacementCounter: 0 } in Glacier.<br/>
		/// </remarks>
		ITeleportableSqt Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
