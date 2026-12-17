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

/// <summary>LevelSetup, in Venice, Warsaw.</summary>
public interface ILevelSetup : IEbxSerializable
{
	/// <summary>In Venice, Warsaw.</summary>
	uint DifficultyIndex { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ForceReloadResources { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<ILevelSetupOption> InclusionOptions { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool IsSaveGame { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Warsaw.</summary>
	string StartPoint { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<string> SubLevelNames { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	List<int> SubLevelStates { get; set; }
}
