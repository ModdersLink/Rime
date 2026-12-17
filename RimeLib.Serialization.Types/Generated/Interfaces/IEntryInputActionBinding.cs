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

/// <summary>EntryInputActionBinding, in Havana, Warsaw.</summary>
public interface IEntryInputActionBinding : IEbxSerializable
{
	/// <summary>In Havana, Warsaw.</summary>
	int Action { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	EntryInputActionType ActionType { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	int Alias { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool Networked { get; set; }
}
