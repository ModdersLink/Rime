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

/// <summary>UINuiSpeechFeedbackWidgetData, in Warsaw.</summary>
public interface IUINuiSpeechFeedbackWidgetData : IBFUIWidgetEntityData
{
	/// <summary>In Warsaw.</summary>
	float FadeOutDuration { get; set; }
	/// <summary>In Warsaw.</summary>
	string FailedIcon { get; set; }
	/// <summary>In Warsaw.</summary>
	float StayDuration { get; set; }
	/// <summary>In Warsaw.</summary>
	string SuccessIcon { get; set; }
}
