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

/// <summary>SensingTemplateData, in Venice, Warsaw.</summary>
public interface ISensingTemplateData : IGameSensingTemplateData
{
	/// <summary>In Venice.</summary>
	double AwareForgetTime { get; set; }
	/// <summary>In Venice.</summary>
	ISensingLimits CombatLimits { get; set; }
	/// <summary>In Venice.</summary>
	string DebugText { get; set; }
	/// <summary>In Venice.</summary>
	double LostForgetTime { get; set; }
	/// <summary>In Venice.</summary>
	float MaximumAlertDistance { get; set; }
	/// <summary>In Venice.</summary>
	float MaximumMergeDistance { get; set; }
	/// <summary>In Venice.</summary>
	float MaximumReadinessRaiseDistance { get; set; }
	/// <summary>In Venice.</summary>
	bool NoticeBullets { get; set; }
	/// <summary>In Venice.</summary>
	ISensingLimits ReadyLimits { get; set; }
	/// <summary>In Venice.</summary>
	ISensingLimits RelaxedLimits { get; set; }
	/// <summary>In Venice.</summary>
	double TimeUntilUnseenIsLost { get; set; }
	/// <summary>In Venice.</summary>
	bool UseSenseSharing { get; set; }
}
