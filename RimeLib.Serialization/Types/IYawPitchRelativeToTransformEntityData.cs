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
	/// YawPitchRelativeToTransformEntityData, declared in Casablanca, Havana, Tunguska, Warsaw.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Havana, Tunguska, Warsaw.<br/>
	/// </remarks>
	public interface IYawPitchRelativeToTransformEntityData :
		IEntityData
	{
		/// <remarks>
		/// HeadTransform: 'LinearTransform' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		ILinearTransform HeadTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PointTowards: 'LinearTransform' in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Casablanca, Havana, Tunguska, Warsaw.<br/>
		/// </remarks>
		ILinearTransform PointTowards
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
