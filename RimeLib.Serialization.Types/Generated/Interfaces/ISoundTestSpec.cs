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

/// <summary>SoundTestSpec, in Venice, Warsaw.</summary>
public interface ISoundTestSpec : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	string Description { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float Duration { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ISoundTestTask> MainStartTask { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ISoundTestTask> MainStopTask { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string Name { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<ISoundTestTask> Tasks { get; set; }
}
