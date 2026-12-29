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
	/// MotionMachineWaypointLocatorData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Glacier.<br/>
	/// </remarks>
	public interface IMotionMachineWaypointLocatorData
	{
		/// <remarks>
		/// TransformWaypointShapeSpace: 'QuatTransformStruct' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { TransAndScale: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, Rotation: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 } } in Glacier.<br/>
		/// </remarks>
		IQuatTransformStruct TransformWaypointShapeSpace
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Channel: 'PublicTransformChannelRef' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { PrivateChannel: { Identifier: { Index: 65535, Flags: 0, Realm: 0 } } } in Glacier.<br/>
		/// </remarks>
		IPublicTransformChannelRef Channel
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
