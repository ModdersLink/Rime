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

/// <summary>VersionData, in Havana, Venice, Warsaw.</summary>
public interface IVersionData : IAsset
{
	string BranchId { get; set; }
	string DateTime { get; set; }
	string GameName { get; set; }
	int Version { get; set; }
	string disclaimer { get; set; }
}
