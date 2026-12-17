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

/// <summary>UIHavanaTextListEntry, in Havana.</summary>
public interface IUIHavanaTextListEntry : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	RefArray<IDataContainer> EnableAwards { get; set; }
	/// <summary>In Havana.</summary>
	string OnTriggered { get; set; }
	/// <summary>In Havana.</summary>
	string Sid { get; set; }
}
