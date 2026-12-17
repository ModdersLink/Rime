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

/// <summary>UIBundleAssetState, in Havana, Venice, Warsaw.</summary>
public interface IUIBundleAssetState : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	string BundlePath { get; set; }
	string ResourceBundleName { get; set; }
	string StateName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string StatePath { get; set; }
	UIState UIState { get; set; }
}
