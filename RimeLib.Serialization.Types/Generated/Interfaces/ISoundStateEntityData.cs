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

/// <summary>SoundStateEntityData, in Venice.</summary>
public interface ISoundStateEntityData : IEntityData
{
	/// <summary>In Venice.</summary>
	CtrRef<ISoundState> SoundState { get; set; }
}
