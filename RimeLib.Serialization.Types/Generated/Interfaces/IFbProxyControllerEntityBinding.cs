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

/// <summary>FbProxyControllerEntityBinding, in Havana, Warsaw.</summary>
public interface IFbProxyControllerEntityBinding : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef Stop { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	IAntRef Trigger { get; set; }
}
