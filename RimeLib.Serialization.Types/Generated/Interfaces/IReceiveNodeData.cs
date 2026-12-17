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

/// <summary>ReceiveNodeData, in Havana, Venice, Warsaw.</summary>
public interface IReceiveNodeData : IAudioGraphNodeData
{
	RefArray<IReceiveEntry> Entries { get; set; }
}
