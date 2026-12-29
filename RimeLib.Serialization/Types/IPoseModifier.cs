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
	/// PoseModifier, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IPoseModifier :
		IDamageModifierBaseData
	{
		/// <summary>
		/// The type of PoseModifier.Pose, which differs between games.
		/// </summary>
		/// <remarks>
		/// CharacterPoseType: 'CharacterPoseType' from Casablanca, Tunguska.<br/>
		/// FBCharacterPoseType: 'FBCharacterPoseType' from Glacier, Kingston.<br/>
		/// </remarks>
		public union PoseUnion(CharacterPoseType, FBCharacterPoseType);

		/// <remarks>
		/// Pose: 'CharacterPoseType' in Casablanca, Tunguska, 'FBCharacterPoseType' in Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Tunguska, 475999738 in Glacier, Kingston.<br/>
		/// </remarks>
		PoseUnion Pose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
