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

/// <summary>SendNodeData, in Havana, Venice, Warsaw.</summary>
public interface ISendNodeData : IAudioGraphNodeData
{
	RefArray<ISendEntry> Entries { get; set; }
}
