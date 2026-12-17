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

/// <summary>Ps3SkuSettings, in Venice.</summary>
public interface IPs3SkuSettings : IEbxSerializable
{
	/// <summary>In Venice.</summary>
	bool GrantsOnlinePass { get; set; }
	/// <summary>In Venice.</summary>
	string SpId { get; set; }
	/// <summary>In Venice.</summary>
	string TitleId { get; set; }
}
