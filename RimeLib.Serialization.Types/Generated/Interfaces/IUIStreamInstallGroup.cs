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

/// <summary>UIStreamInstallGroup, in Havana, Warsaw.</summary>
public interface IUIStreamInstallGroup : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	bool DisableIfIncomplete { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string GroupId { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string MainMenuSid { get; set; }
}
