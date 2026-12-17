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

/// <summary>GameAnimationConfig, in Venice.</summary>
public interface IGameAnimationConfig : IAsset
{
	/// <summary>In Venice.</summary>
	bool ClientEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool ServerEnable { get; set; }
	/// <summary>In Venice.</summary>
	bool UseRawGamepadInput { get; set; }
}
