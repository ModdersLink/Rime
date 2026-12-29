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
	/// SoldierPhysicsOcclusionComponentData, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface ISoldierPhysicsOcclusionComponentData :
		IOcclusionBaseComponentData
	{
		/// <remarks>
		/// GeneralSettings: 'SoldierPhysicsOcclusionExpandSettings' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Blittable in Kingston.<br/>
		/// Default: { Scale: { X: 1.0, Y: 1.0, Z: 1.0 }, ExpandWithBoneIndices: null, MinThreshold: 75.0, ExpandWithRootPosition: true } in Glacier, { Scale: { X: 1.0, Y: 1.0, Z: 1.0 }, ExpandWithBoneIndex: -1, MinThreshold: 75.0, ExpandWithRootPosition: true } in Kingston.<br/>
		/// </remarks>
		ISoldierPhysicsOcclusionExpandSettings GeneralSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverridesPerPose: 'SoldierPhysicsOcclusionExpandSettingsForPose[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<ISoldierPhysicsOcclusionExpandSettingsForPose> OverridesPerPose
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0xb176c0b5: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: false in Glacier.<br/>
		/// </remarks>
		bool _field_0xb176c0b5
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
