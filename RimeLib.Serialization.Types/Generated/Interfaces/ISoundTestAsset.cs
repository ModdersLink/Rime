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

/// <summary>SoundTestAsset, in Venice, Warsaw.</summary>
public interface ISoundTestAsset : IAsset
{
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ISoundTestSuite> Suites { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ISoundTestTaskSpec> TaskSpecs { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ISoundTestSpec> TestSpecs { get; set; }
}
