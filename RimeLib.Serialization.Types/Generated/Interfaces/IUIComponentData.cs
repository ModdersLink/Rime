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

/// <summary>UIComponentData, in Havana, Venice, Warsaw.</summary>
public interface IUIComponentData : IAsset
{
	List<string> DataSources { get; set; }
	string ShortName { get; set; }
	UIUpdateType UpdateType { get; set; }
	int UpdatesPerSecond { get; set; }
}
