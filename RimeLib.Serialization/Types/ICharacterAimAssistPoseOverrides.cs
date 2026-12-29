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
	/// CharacterAimAssistPoseOverrides, declared in Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Kingston.<br/>
	/// </remarks>
	public interface ICharacterAimAssistPoseOverrides
	{
		/// <remarks>
		/// BoundingBox: 'CharacterAimAssistBoundingBox' in Kingston.<br/>
		/// Flags: Blittable in Kingston.<br/>
		/// Default: { HalfWidth: 0.5, HalfHeight: 1.0 } in Kingston.<br/>
		/// </remarks>
		ICharacterAimAssistBoundingBox BoundingBox
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pose: 'FBCharacterPoseType' in Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 2020994791 in Kingston.<br/>
		/// </remarks>
		FBCharacterPoseType Pose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
