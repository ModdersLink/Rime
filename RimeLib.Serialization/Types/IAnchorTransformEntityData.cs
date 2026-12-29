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
	/// AnchorTransformEntityData, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis.<br/>
	/// </remarks>
	public interface IAnchorTransformEntityData :
		IEntityData
	{
		/// <remarks>
		/// Anchor: 'Vec2' in Genesis.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis.<br/>
		/// Default: { x: 0.0, y: 0.0 } in Genesis.<br/>
		/// </remarks>
		IVec2 Anchor
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UseSafezone: 'Boolean' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: true in Genesis.<br/>
		/// </remarks>
		bool UseSafezone
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
