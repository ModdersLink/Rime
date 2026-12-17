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

/// <summary>LevelSaveData, in Venice.</summary>
public interface ILevelSaveData : IDataContainer
{
	/// <summary>In Venice.</summary>
	List<string> SaveNames { get; set; }
	/// <summary>In Venice.</summary>
	uint SaveSize { get; set; }
}
