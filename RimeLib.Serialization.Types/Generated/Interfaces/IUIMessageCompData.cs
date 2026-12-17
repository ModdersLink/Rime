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

/// <summary>UIMessageCompData, in Venice.</summary>
public interface IUIMessageCompData : IUIComponentData
{
	/// <summary>In Venice.</summary>
	IMessageInfo ChatMessageInfo { get; set; }
	/// <summary>In Venice.</summary>
	List<string> ForceSubtitlesForTheseLevels { get; set; }
	/// <summary>In Venice.</summary>
	List<string> ForceSubtitlesOffForTheseLevels { get; set; }
	/// <summary>In Venice.</summary>
	IMessageInfo GameMessageInfo { get; set; }
	/// <summary>In Venice.</summary>
	IMessageInfo GunMasterMessageInfo { get; set; }
	/// <summary>In Venice.</summary>
	IMessageInfo KillMessageInfo { get; set; }
	/// <summary>In Venice.</summary>
	IMessageInfo KillScoreMessageInfo { get; set; }
	/// <summary>In Venice.</summary>
	IMessageInfo LocalKillMessageInfo { get; set; }
	/// <summary>In Venice.</summary>
	IMessageInfo LogLinesMessageInfo { get; set; }
	/// <summary>In Venice.</summary>
	IMessageInfo OutOfBoundsMessageInfo { get; set; }
	/// <summary>In Venice.</summary>
	IMessageInfo RewardMessageInfo { get; set; }
	/// <summary>In Venice.</summary>
	float ScoreAggregateTime { get; set; }
	/// <summary>In Venice.</summary>
	IMessageInfo ScoreMajorMessageInfo { get; set; }
	/// <summary>In Venice.</summary>
	IMessageInfo ScoreMessageInfo { get; set; }
	/// <summary>In Venice.</summary>
	IMessageInfo ScoreMinorMessageInfo { get; set; }
	/// <summary>In Venice.</summary>
	IMessageInfo ServerAdminYellMessageInfo { get; set; }
	/// <summary>In Venice.</summary>
	IMessageInfo StaticMessageInfo { get; set; }
	/// <summary>In Venice.</summary>
	IMessageInfo SubtitleMessageInfo { get; set; }
	/// <summary>In Venice.</summary>
	IMessageInfo TooltipMessageInfo { get; set; }
}
