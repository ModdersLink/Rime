///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System.Collections.Generic;
using RimeLib.Frostbite.Core;
using RimeLib.Serialization;

namespace RimeLib.Serialization.Types;

/// <summary>VoiceOverDialogTake, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverDialogTake : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	List<IVoiceOverDialogTakeSoundParameter> TakeSoundParameters { get; set; }
	CtrRef<ISoundWaveAsset> Wave { get; set; }
}
