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

/// <summary>UILevelStatData, in Havana, Venice, Warsaw.</summary>
public interface IUILevelStatData : IEbxSerializable
{
	string StatEasy { get; set; }
	string StatHard { get; set; }
	string StatHardcore { get; set; }
	string StatMedium { get; set; }
}
