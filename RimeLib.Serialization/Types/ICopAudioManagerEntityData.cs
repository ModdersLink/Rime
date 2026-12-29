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
	/// CopAudioManagerEntityData, declared in Genesis, Roboto.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Genesis, Roboto.<br/>
	/// </remarks>
	public interface ICopAudioManagerEntityData :
		IGameVarInterfaceData,
		IEntityData
	{
		/// <remarks>
		/// NumberOfLoudhailerVoices: 'Int32' in Genesis, Roboto.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis, Roboto.<br/>
		/// Default: 1 in Genesis, Roboto.<br/>
		/// </remarks>
		int NumberOfLoudhailerVoices
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// NumberOfSirenTypes: 'Int32' in Genesis.<br/>
		/// Flags: Blittable | LayoutImmutable in Genesis.<br/>
		/// Default: 1 in Genesis.<br/>
		/// </remarks>
		int NumberOfSirenTypes
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// VoiceOverSystem: 'VoiceOverSystemAsset' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IVoiceOverSystemAsset? VoiceOverSystem
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// GameVars: 'GameVarSystem' in Genesis.<br/>
		/// Flags: none in Genesis.<br/>
		/// </remarks>
		IGameVarSystem? GameVars
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
