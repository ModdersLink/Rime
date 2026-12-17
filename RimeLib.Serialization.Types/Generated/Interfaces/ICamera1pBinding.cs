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

/// <summary>Camera1pBinding, in Havana, Warsaw.</summary>
public interface ICamera1pBinding : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef ForceAnimatedCamera { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef ForceRender1pInForeground { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef Render1pInBackground { get; set; }
}
