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

/// <summary>StaticListItem, in Havana, Venice, Warsaw.</summary>
public interface IStaticListItem : IEbxSerializable
{
	bool AppendPlatformToSID { get; set; }
	bool ExcludeInRetail { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string ItemIndex { get; set; }
	string ItemName { get; set; }
}
