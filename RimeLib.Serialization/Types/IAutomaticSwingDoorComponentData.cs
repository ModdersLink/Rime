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
	/// AutomaticSwingDoorComponentData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAutomaticSwingDoorComponentData :
		IAutomaticDoorComponentData
	{
		/// <remarks>
		/// ActionRuntimeData: 'SwingDoorRuntimeData' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { TransitionDamageCenterOpenOut: { X: 0.0, Y: 0.0, Z: 0.0 }, OpenInRotation: { X: 0.0, Y: 0.0, Z: 0.0, w: 1.0 }, TransitionDamageHalfExtents: { X: 0.0, Y: 0.0, Z: 0.0 }, TransitionDamageCenterOpenIn: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ISwingDoorRuntimeData ActionRuntimeData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
