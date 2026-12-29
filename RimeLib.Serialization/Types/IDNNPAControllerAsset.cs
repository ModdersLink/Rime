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
	/// DNNPAControllerAsset, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, FC26.<br/>
	/// </remarks>
	public interface IDNNPAControllerAsset :
		IControllerAsset
	{
		/// <remarks>
		/// Target: 'AntAsset' in FC25, FC26.<br/>
		/// Flags: none in FC25, FC26.<br/>
		/// </remarks>
		IAntAsset? Target
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DNNPABlendData: 'DNNPABlendData' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { DNNHeadVelocity: 25.0, DNNHeadWeight: 0.0, DNNHeadYawMax: 120.0, DNNHeadPitchForwardMax: 60.0, DNNHeadPitchSideMax: 40.0, DNNHeadPitchForwardMin: 75.0, DNNHeadPitchSideMin: 40.0, DNNHeadDirectBehindYawZone: 135.0, DNNHeadDirectBehindPitchZone: 140.0, DNNHeadDirectAbovePitchZone: 60.0 } in FC25, FC26.<br/>
		/// </remarks>
		IDNNPABlendData DNNPABlendData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
