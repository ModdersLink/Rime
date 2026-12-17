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

/// <summary>LinkReceiveNodeEntry, in Warsaw.</summary>
public interface ILinkReceiveNodeEntry : IAudioGraphNodePortGroup
{
	/// <summary>In Warsaw.</summary>
	IAudioGraphNodePort Output { get; set; }
	/// <summary>In Warsaw.</summary>
	CtrRef<ILinkSendNodeEntry> Sender { get; set; }
}
