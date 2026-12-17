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

/// <summary>WebBrowserBundleAsset, in Havana, Warsaw.</summary>
public interface IWebBrowserBundleAsset : IAsset
{
	/// <summary>In Havana, Warsaw.</summary>
	string BundlePath { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> Fonts { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	List<string> LocalURLs { get; set; }
}
