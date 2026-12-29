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
	/// GarageSlotScoringRule, declared in Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Roboto.<br/>
	/// </remarks>
	public interface IGarageSlotScoringRule :
		IScoringRule
	{
		/// <remarks>
		/// PrioritizedLocation: 'Vec3' in Roboto.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in Roboto.<br/>
		/// Default: { x: 0.0, y: 0.0, z: 0.0 } in Roboto.<br/>
		/// </remarks>
		IVec3 PrioritizedLocation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
