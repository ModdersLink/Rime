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
	/// SimpleHeliCameraTransformerEntityData, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface ISimpleHeliCameraTransformerEntityData :
		ICameraTransformerEntityData
	{
		/// <remarks>
		/// MoveFrame: 'LinearTransform' in Casablanca.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca.<br/>
		/// </remarks>
		ILinearTransform MoveFrame
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
