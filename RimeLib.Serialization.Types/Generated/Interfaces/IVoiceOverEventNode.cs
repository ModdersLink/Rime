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

/// <summary>VoiceOverEventNode, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverEventNode : IVoiceOverStructureNode
{
	CtrRef<IVoiceOverEvent> Event { get; set; }
	CtrRef<IVoiceOverIntervalNode> Interval { get; set; }
	RefArray<IVoiceOverValueRedirect> Redirects { get; set; }
	RefArray<IVoiceOverStructureNode> Relationship { get; set; }
}
