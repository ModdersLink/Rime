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

/// <summary>SubtitleDataNode, in Venice.</summary>
public interface ISubtitleDataNode : ITreeNodeBase
{
	/// <summary>In Venice.</summary>
	float DisplayTime { get; set; }
	/// <summary>In Venice.</summary>
	string SID1 { get; set; }
	/// <summary>In Venice.</summary>
	string SID2 { get; set; }
	/// <summary>In Venice.</summary>
	float Time { get; set; }
}
