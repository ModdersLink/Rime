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

/// <summary>LinkSendNodeData, in Warsaw.</summary>
public interface ILinkSendNodeData : IAudioGraphNodeData
{
	/// <summary>In Warsaw.</summary>
	RefArray<ILinkSendNodeEntry> Entries { get; set; }
}
