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

/// <summary>ValueDebugNodeData, in Venice, Warsaw.</summary>
public interface IValueDebugNodeData : IAudioGraphNodeData
{
	/// <summary>In Warsaw.</summary>
	bool Enabled { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	RefArray<IDebugValueInput> Values { get; set; }
}
