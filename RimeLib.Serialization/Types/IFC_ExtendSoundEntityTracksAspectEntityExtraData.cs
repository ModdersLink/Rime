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
	/// FC_ExtendSoundEntityTracksAspectEntityExtraData, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IFC_ExtendSoundEntityTracksAspectEntityExtraData :
		IFC_AspectExtraData
	{
		/// <remarks>
		/// SoundPatchReferences: 'LegacyBaseSoundAsset[]' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// </remarks>
		IList<ILegacyBaseSoundAsset?> SoundPatchReferences
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
