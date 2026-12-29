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
	/// AntAudioBlackboardAsset, declared in NFS12.
	/// </summary>
	/// <remarks>
	/// Flags: Class in NFS12.<br/>
	/// </remarks>
	public interface IAntAudioBlackboardAsset :
		IAsset
	{
		/// <remarks>
		/// AntGameStates: 'AntAudioBlackboardBinding' in NFS12.<br/>
		/// Flags: none in NFS12.<br/>
		/// Default: { ActionState: { AssetId: -1 }, ESC_Intensity: { AssetId: -1 } } in NFS12.<br/>
		/// </remarks>
		IAntAudioBlackboardBinding AntGameStates
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
