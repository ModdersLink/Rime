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

/// <summary>MultipleTransformEntry, in Havana, Warsaw.</summary>
public interface IMultipleTransformEntry : IAudioGraphNodePortGroup
{
	/// <summary>In Havana, Warsaw.</summary>
	AngleUnit AngleUnit { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	SimpleTransformOperation Operation { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Y { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAudioGraphNodePort Z { get; set; }
}
