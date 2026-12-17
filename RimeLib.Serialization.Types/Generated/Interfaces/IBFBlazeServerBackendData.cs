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

/// <summary>BFBlazeServerBackendData, in Havana, Warsaw.</summary>
public interface IBFBlazeServerBackendData : IBlazeServerBackendData
{
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IBattlelogConfigData> BattlelogConfiguration { get; set; }
}
