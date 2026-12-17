///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

namespace RimeLib.Serialization.Types;

/// <summary>UpdatePass, in Havana, Venice, Warsaw: every game's members, numbered by Rime, never written to a file.</summary>
public enum UpdatePass
{
	UpdatePass_PreSim,
	UpdatePass_PostSim,
	UpdatePass_PostFrame,
	UpdatePass_FrameInterpolation,
	UpdatePass_PreInput,
	UpdatePass_PreFrame,
	UpdatePass_PreAnimation,
	UpdatePass_AnimationAttach,
	UpdatePass_PostAnimation,
	UpdatePass_RealTimeUserInterface,
	UpdatePass_Count,
}
