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

/// <summary>LinkReceiveNodeData, in Warsaw.</summary>
public interface ILinkReceiveNodeData : IAudioGraphNodeData
{
	/// <summary>In Warsaw.</summary>
	RefArray<ILinkReceiveNodeEntry> Entries { get; set; }
}
