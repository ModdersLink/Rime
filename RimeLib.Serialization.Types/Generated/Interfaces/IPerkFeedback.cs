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

/// <summary>PerkFeedback, in Havana.</summary>
public interface IPerkFeedback : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	CtrRef<IDataContainer> IconFillData { get; set; }
	/// <summary>In Havana.</summary>
	float IconPulseRate { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 IconRect { get; set; }
	/// <summary>In Havana.</summary>
	Vec4 IconRectMinimized { get; set; }
	/// <summary>In Havana.</summary>
	string IconTextureId { get; set; }
	/// <summary>In Havana.</summary>
	float IconTransitionTime { get; set; }
}
