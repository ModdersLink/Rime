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

/// <summary>SoundGraphData, in Havana, Venice, Warsaw.</summary>
public interface ISoundGraphData : IAudioGraphData
{
	ISoundGraphInfo Info { get; set; }
	RefArray<IAudioGraphEvent> InputEvents { get; set; }
	RefArray<IAudioGraphParameter> InputParameters { get; set; }
	RefArray<IAudioGraphEvent> OutputEvents { get; set; }
	RefArray<IAudioGraphParameter> OutputParameters { get; set; }
}
