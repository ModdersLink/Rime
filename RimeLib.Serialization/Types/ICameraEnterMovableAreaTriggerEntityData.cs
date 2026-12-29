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
	/// CameraEnterMovableAreaTriggerEntityData, declared in Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Warsaw.<br/>
	/// </remarks>
	public interface ICameraEnterMovableAreaTriggerEntityData :
		ICameraEnterAreaTriggerEntityData
	{
		/// <remarks>
		/// GeometryTransform: 'LinearTransform' in Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Warsaw.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Warsaw.<br/>
		/// </remarks>
		ILinearTransform GeometryTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
