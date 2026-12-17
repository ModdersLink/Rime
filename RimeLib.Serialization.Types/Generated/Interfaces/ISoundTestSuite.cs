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

/// <summary>SoundTestSuite, in Venice, Warsaw.</summary>
public interface ISoundTestSuite : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ISoundAsset> Assets { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool ProfileTests { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ISoundTestSpec> Tests { get; set; }
}
