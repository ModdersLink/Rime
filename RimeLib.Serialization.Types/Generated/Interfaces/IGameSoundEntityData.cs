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

/// <summary>GameSoundEntityData, in Venice.</summary>
public interface IGameSoundEntityData : IGameEntityData
{
	/// <summary>In Venice.</summary>
	bool PlayOnCreation { get; set; }
	/// <summary>In Venice.</summary>
	CtrRef<ISoundAsset> Sound { get; set; }
}
