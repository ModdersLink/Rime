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

/// <summary>WebBrowserSettings, in Havana, Warsaw.</summary>
public interface IWebBrowserSettings : ISystemSettings
{
	/// <summary>In Havana, Warsaw.</summary>
	string ApplicationName { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string CursiveFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string DefaultCSS { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string FantasyFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MonospaceFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SansSerifFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SerifFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string StandardFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SystemFont { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SystemFontBold { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	CtrRef<IWebBrowserBundleAsset> WebBrowserBundle { get; set; }
}
