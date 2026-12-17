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

/// <summary>UILicenseDescription, in Havana, Venice, Warsaw.</summary>
public interface IUILicenseDescription : IUIItemDescription
{
	string LicenseId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string Name { get; set; }
	string PopupText { get; set; }
}
