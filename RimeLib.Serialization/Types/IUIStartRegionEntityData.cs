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
	/// UIStartRegionEntityData, declared in Jupiter.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Jupiter.<br/>
	/// </remarks>
	public interface IUIStartRegionEntityData :
		IEntityData
	{
		/// <remarks>
		/// StreamDistanceUI: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 200.0 in Jupiter.<br/>
		/// </remarks>
		float StreamDistanceUI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Transform: 'LinearTransform' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { right: { x: 1.0, y: 0.0, z: 0.0 }, up: { x: 0.0, y: 1.0, z: 0.0 }, forward: { x: 0.0, y: 0.0, z: 1.0 }, trans: { x: 0.0, y: 0.0, z: 0.0 } } in Jupiter.<br/>
		/// </remarks>
		ILinearTransform Transform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StreamDistanceAR: 'Float32' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: 200.0 in Jupiter.<br/>
		/// </remarks>
		float StreamDistanceAR
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeightOffset: 'Vec2' in Jupiter.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Jupiter.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Jupiter.<br/>
		/// </remarks>
		IVec2 HeightOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MapToRoad: 'Boolean' in Jupiter.<br/>
		/// Flags: Blittable | LayoutImmutable in Jupiter.<br/>
		/// Default: true in Jupiter.<br/>
		/// </remarks>
		bool MapToRoad
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
