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

/// <summary>UIHavanaBigObjectiveDisplayData, in Havana.</summary>
public interface IUIHavanaBigObjectiveDisplayData : IEbxSerializable
{
	/// <summary>In Havana.</summary>
	bool AnnounceCompletion { get; set; }
	/// <summary>In Havana.</summary>
	string CompletedSid { get; set; }
	/// <summary>In Havana.</summary>
	float FadeInDuration { get; set; }
	/// <summary>In Havana.</summary>
	float FadeOutDuration { get; set; }
	/// <summary>In Havana.</summary>
	string FailedSid { get; set; }
	/// <summary>In Havana.</summary>
	float MoveDuration { get; set; }
	/// <summary>In Havana.</summary>
	float ShowDuration { get; set; }
}
