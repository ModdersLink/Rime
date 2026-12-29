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
	/// ManeuverSlotDef, declared in Genesis.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Genesis.<br/>
	/// </remarks>
	public interface IManeuverSlotDef
	{
		/// <remarks>
		/// localOffset: 'Vec3' in Genesis.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Genesis.<br/>
		/// Default: { x: 0.0, y: 0.0, z: -5.0 } in Genesis.<br/>
		/// </remarks>
		IVec3 localOffset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// slot: 'ManeuverSlot' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 0 in Genesis.<br/>
		/// </remarks>
		ManeuverSlot slot
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// priority: 'Float32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 1.0 in Genesis.<br/>
		/// </remarks>
		float priority
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// allowedManeuvers: 'Maneuver[]' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IList<Maneuver> allowedManeuvers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
