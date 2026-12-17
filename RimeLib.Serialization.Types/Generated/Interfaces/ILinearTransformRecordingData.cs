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

/// <summary>LinearTransformRecordingData, in Venice.</summary>
public interface ILinearTransformRecordingData : IPropertyRecordingData
{
	/// <summary>In Venice.</summary>
	List<LinearTransform> Values { get; set; }
}
