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
	/// VoiceOverAnimationComponentData, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface IVoiceOverAnimationComponentData :
		IGameComponentData
	{
		/// <remarks>
		/// VOAmplitudeParam: 'CString' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: LayoutImmutable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: "" in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		string VOAmplitudeParam
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VOAmplitudeMultiplier: 'Float32' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston.<br/>
		/// </remarks>
		float VOAmplitudeMultiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VOBinding: 'AnimationVOBinding' in Casablanca, Glacier, Kingston.<br/>
		/// Flags: Blittable in Casablanca, Kingston, none in Glacier.<br/>
		/// Default: { HasAnimationData: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, IsPlaying: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 }, Amplitude: { AssetGuid: "00000000-0000-0000-0000-000000000000", ProjectId: 0 } } in Casablanca, { Amplitude: { AssetRef: null }, HasAnimationData: { AssetRef: null }, IsPlaying: { AssetRef: null } } in Glacier, { Amplitude: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, HasAnimationData: { AssetGuid: "00000000-0000-0000-0000-000000000000" }, IsPlaying: { AssetGuid: "00000000-0000-0000-0000-000000000000" } } in Kingston.<br/>
		/// </remarks>
		IAnimationVOBinding VOBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ProxyBankPointer: 'AntRef' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { AssetRef: null } in Glacier.<br/>
		/// </remarks>
		IAntRef ProxyBankPointer
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
