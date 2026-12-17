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

/// <summary>VoiceOverDialogClip, in Havana, Venice, Warsaw.</summary>
public interface IVoiceOverDialogClip : IDataContainer
{
	CtrRef<IVoiceOverDialogClipEvents> Events { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MaxOffset { get; set; }
	/// <summary>In Havana, Warsaw.</summary>
	float MinOffset { get; set; }
	/// <summary>In Venice.</summary>
	float Offset { get; set; }
	RefArray<IVoiceOverDialogClip> OffsetReferences { get; set; }
	List<IVoiceOverDialogTake> Takes { get; set; }
	/// <summary>In Havana.</summary>
	uint TimeLineNameHash { get; set; }
}
