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

/// <summary>GameAnimationSettings, in Havana, Venice, Warsaw.</summary>
public interface IGameAnimationSettings : ISystemSettings
{
	List<string> AntOnClientOnlyGamemodes { get; set; }
	bool ClientEnable { get; set; }
	bool ServerEnable { get; set; }
	float TemporalLoddingFarDistance { get; set; }
	float TemporalLoddingFifthDeltaTime { get; set; }
	float TemporalLoddingFifthDistance { get; set; }
	float TemporalLoddingFirstDeltaTime { get; set; }
	float TemporalLoddingFirstDistance { get; set; }
	float TemporalLoddingFourthDeltaTime { get; set; }
	float TemporalLoddingFourthDistance { get; set; }
	float TemporalLoddingSecondDeltaTime { get; set; }
	float TemporalLoddingSecondDistance { get; set; }
	float TemporalLoddingSixthDeltaTime { get; set; }
	float TemporalLoddingSixthDistance { get; set; }
	float TemporalLoddingThirdDeltaTime { get; set; }
	float TemporalLoddingThirdDistance { get; set; }
	bool UseAnimationDrivenCharacter { get; set; }
	bool UseRawGamepadInput { get; set; }
}
