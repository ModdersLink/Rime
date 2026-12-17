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

/// <summary>EntryComponentSoundData, in Havana, Venice, Warsaw.</summary>
public interface IEntryComponentSoundData : IDataContainer
{
	List<IStanceSwitchSoundData> StanceSounds { get; set; }
	CtrRef<ISoundAsset> StanceSwitchSound { get; set; }
}
