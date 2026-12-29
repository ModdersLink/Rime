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
	/// FifaDebugCrowdPlacementEntityData, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IFifaDebugCrowdPlacementEntityData :
		ICrowdPlacementBaseEntityData
	{
		/// <remarks>
		/// GridSpacing: 'Vec2' in FC25, FC26.<br/>
		/// Flags: Blittable | Homogeneous | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: { x: 2.0, y: 3.0 } in FC25.<br/>
		/// </remarks>
		IVec2 GridSpacing
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
