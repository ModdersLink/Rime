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

/// <summary>UINPXTooltipEntityData, in Havana, Warsaw.</summary>
public interface IUINPXTooltipEntityData : IEntityData, IDataBusPeer
{
	/// <summary>In Havana.</summary>
	bool CanInterrupt { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool EatAllInput { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	/// <summary>Inherited from two bases; this one name reaches both.</summary>
	new uint Flags { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	uint LayoutIndex { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	RefArray<IUINPXLine> NPXLines { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	Realm Realm { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool RunOnce { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool SaveWhenClosed { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string SharedID { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool ShowCloseButton { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float Timer { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	string TooltipTitle { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	bool UsePresetLayout { get; set; }
}
