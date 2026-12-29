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
	/// CraniumHairDecalColorPreset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface ICraniumHairDecalColorPreset :
		ICraniumColorPreset
	{
		/// <remarks>
		/// RecolorAdjustments: 'CraniumDecalRecolorAdjustments' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { RecolorTertiary: { x: 1.0, y: 1.0, z: 1.0 }, RecolorPrimary: { x: 1.0, y: 1.0, z: 1.0 }, RecolorSecondary: { x: 1.0, y: 1.0, z: 1.0 } } in FC25, FC26.<br/>
		/// </remarks>
		ICraniumDecalRecolorAdjustments RecolorAdjustments
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
