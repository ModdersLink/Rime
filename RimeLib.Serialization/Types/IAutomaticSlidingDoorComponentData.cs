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
	/// AutomaticSlidingDoorComponentData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAutomaticSlidingDoorComponentData :
		IAutomaticDoorComponentData
	{
		/// <remarks>
		/// ActionRuntimeData: 'SlidingDoorRuntimeData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { TransitionDamageHalfExtents: { X: 0.0, Y: 0.0, Z: 0.0 }, TransitionDamageCenter: { X: 0.0, Y: 0.0, Z: 0.0 }, OpenLength: 0.0 } in Glacier.<br/>
		/// </remarks>
		ISlidingDoorRuntimeData ActionRuntimeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
