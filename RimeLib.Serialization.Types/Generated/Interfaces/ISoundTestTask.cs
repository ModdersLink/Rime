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

/// <summary>SoundTestTask, in Venice, Warsaw.</summary>
public interface ISoundTestTask : IDataContainer
{
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ISoundTestTaskParam> Param { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	uint Repetitions { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	CtrRef<ISoundTestTaskSpec> Spec { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float StartTime { get; set; }
}
