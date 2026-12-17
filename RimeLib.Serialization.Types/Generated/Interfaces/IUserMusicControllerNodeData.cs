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

/// <summary>UserMusicControllerNodeData, in Venice, Warsaw.</summary>
public interface IUserMusicControllerNodeData : IAudioGraphNodeData
{
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort Override { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	IAudioGraphNodePort Restore { get; set; }
	/// <summary>In Venice, Warsaw.</summary>
	bool RestoreOnDeactivated { get; set; }
}
