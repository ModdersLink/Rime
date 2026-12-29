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
	/// DebugSoundBankAssetNodeData, declared in Contact, DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact, DAI.<br/>
	/// </remarks>
	public interface IDebugSoundBankAssetNodeData :
		IAudioGraphNodeData
	{
		/// <remarks>
		/// Asset: 'SoundBankAsset' in Contact, DAI.<br/>
		/// Flags: none in Contact, DAI.<br/>
		/// </remarks>
		ISoundBankAsset? Asset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Hash: 'UInt32' in Contact, DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, DAI.<br/>
		/// Default: 4294967295 in Contact, DAI.<br/>
		/// </remarks>
		uint Hash
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Output: 'AudioGraphNodePort' in Contact, DAI.<br/>
		/// Flags: Blittable in Contact, DAI.<br/>
		/// Default: { UnconnectedValue: 0.0, ValueIndex: 0, IsConnected: false } in Contact, DAI.<br/>
		/// </remarks>
		IAudioGraphNodePort Output
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
