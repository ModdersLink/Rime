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

/// <summary>Ps4PresenceBackendData, in Havana, Warsaw.</summary>
public interface IPs4PresenceBackendData : IPresenceBackendData
{
	/// <summary>In Havana, Warsaw.</summary>
	IPs4AgeSettings AgeSettings { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IPs4TitleData DefaultTitleData { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<IPs4TitleData> TitleData { get; set; }
}
