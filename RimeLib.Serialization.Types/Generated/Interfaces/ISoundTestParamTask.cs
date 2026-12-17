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

/// <summary>SoundTestParamTask, in Venice, Warsaw.</summary>
public interface ISoundTestParamTask : ISoundTestTaskSpec
{
	/// <summary>In Venice, Warsaw.</summary>
	SoundTestParamBehavior Behavior { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float InitialValue { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	string ParamName { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float RangeMax { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	float RangeMin { get; set; }
}
