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

/// <summary>UICustomizeStateEntityData, in Warsaw.</summary>
public interface IUICustomizeStateEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Warsaw.</summary>
	int NextSlot { get; set; }
	/// <summary>In Warsaw.</summary>
	int NextState { get; set; }
	/// <summary>In Warsaw.</summary>
	int NextTab { get; set; }
	/// <summary>In Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Warsaw.</summary>
	int SelectedItemId { get; set; }
	/// <summary>In Warsaw.</summary>
	int TargetState { get; set; }
}
