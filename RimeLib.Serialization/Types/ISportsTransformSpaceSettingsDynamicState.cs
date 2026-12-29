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
	/// SportsTransformSpaceSettingsDynamicState, declared in Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Madden25.<br/>
	/// </remarks>
	public interface ISportsTransformSpaceSettingsDynamicState
	{
		/// <remarks>
		/// CurrentSettings: 'SportsTSSettings' in Madden25.<br/>
		/// Flags: none in Madden25.<br/>
		/// Default: { LodGroupOverride: null, RigamateLodGroup: { BodyGraph3Threshold: 3.0, FaceGraphThreshold: 1.0, BodyGraph1Threshold: 1.0, BodyGraph2Threshold: 2.0 }, UseCustomLodDetermination: false } in Madden25.<br/>
		/// </remarks>
		ISportsTSSettings CurrentSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FieldFlagChanged0: 'UInt8' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: 0 in Madden25.<br/>
		/// </remarks>
		byte FieldFlagChanged0
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
