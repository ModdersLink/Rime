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
	/// CinematicInteractionHandlerEntityData, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface ICinematicInteractionHandlerEntityData :
		IEntityData
	{
		/// <remarks>
		/// InteractTransform: 'LinearTransform' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Right: { X: 1.0, Y: 0.0, Z: 0.0 }, Up: { X: 0.0, Y: 1.0, Z: 0.0 }, Forward: { X: 0.0, Y: 0.0, Z: 1.0 }, Trans: { X: 0.0, Y: 0.0, Z: 0.0 } } in Glacier.<br/>
		/// </remarks>
		ILinearTransform InteractTransform
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// InteractData: 'CinematicInteractionInteract' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AnimationConfiguration: null, InteractionBehavior: null, TransformBehavior: 0, InteractNameHash: 0 } in Glacier.<br/>
		/// </remarks>
		ICinematicInteractionInteract InteractData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x5046c735: 'CinematicInteractionControllableInputType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1 in Glacier.<br/>
		/// </remarks>
		CinematicInteractionControllableInputType _field_0x5046c735
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
