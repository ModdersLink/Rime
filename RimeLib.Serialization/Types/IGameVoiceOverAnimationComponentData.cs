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
	/// GameVoiceOverAnimationComponentData, declared in Pamplona.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Pamplona.<br/>
	/// </remarks>
	public interface IGameVoiceOverAnimationComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// FaceFlappyAplitudeParam: 'CString' in Pamplona.<br/>
		/// Flags: LayoutImmutable in Pamplona.<br/>
		/// Default: "" in Pamplona.<br/>
		/// </remarks>
		string FaceFlappyAplitudeParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FaceFlappyMouth: 'FaceFlappyMouthBinding' in Pamplona.<br/>
		/// Flags: none in Pamplona.<br/>
		/// Default: { FaceFlappyMouthEnabled: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, FaceFlappyMouthAmplitude: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Pamplona.<br/>
		/// </remarks>
		IFaceFlappyMouthBinding FaceFlappyMouth
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
