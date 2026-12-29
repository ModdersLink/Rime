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
	/// SoldierPhysicsOcclusionExpandSettingsForPose, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier, Blittable | ValueType in Kingston.<br/>
	/// </remarks>
	public interface ISoldierPhysicsOcclusionExpandSettingsForPose
	{
		/// <remarks>
		/// Settings: 'SoldierPhysicsOcclusionExpandSettings' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { Scale: { X: 1.0, Y: 1.0, Z: 1.0 }, ExpandWithBoneIndices: null, MinThreshold: 75.0, ExpandWithRootPosition: true } in Glacier, { Scale: { X: 1.0, Y: 1.0, Z: 1.0 }, ExpandWithBoneIndex: -1, MinThreshold: 75.0, ExpandWithRootPosition: true } in Kingston.<br/>
		/// </remarks>
		ISoldierPhysicsOcclusionExpandSettings Settings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Pose: 'FBCharacterPoseType' in Glacier, Kingston.<br/>
		/// Flags: Blittable in Glacier, Blittable | LayoutImmutable in Kingston.<br/>
		/// Default: 475999738 in Glacier, Kingston.<br/>
		/// </remarks>
		FBCharacterPoseType Pose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
