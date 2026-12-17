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

/// <summary>SquadDeployQuickmatchData, in Warsaw.</summary>
public interface ISquadDeployQuickmatchData : ICustomOptionData
{
	/// <summary>In Warsaw.</summary>
	List<ISquadDeployMapPackData> MapPacks { get; set; }
}
