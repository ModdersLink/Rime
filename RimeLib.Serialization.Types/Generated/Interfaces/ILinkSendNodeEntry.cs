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

/// <summary>LinkSendNodeEntry, in Warsaw.</summary>
public interface ILinkSendNodeEntry : IAudioGraphNodePortGroup
{
	/// <summary>In Warsaw.</summary>
	IAudioGraphNodePort Input { get; set; }
	/// <summary>In Warsaw.</summary>
	string SendName { get; set; }
}
