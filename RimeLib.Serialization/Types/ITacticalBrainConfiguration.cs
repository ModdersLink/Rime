///////////////////////////////////////////////////////////////
//                                                           //
// This is an automatically generated file.                  //
// Do *NOT* modify unless you really know what you're doing. //
//                                                           //
///////////////////////////////////////////////////////////////

using System;
using System.Collections.Generic;
using RimeLib.Frostbite.Core;

namespace Rime.Serialization.Types
{
	/// <summary>
	/// TacticalBrainConfiguration, declared in DAI.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI.<br/>
	/// Default of SystemSettings.Name: "TacticalBrainConfiguration" in DAI.<br/>
	/// </remarks>
	public interface ITacticalBrainConfiguration :
		ISystemSettings
	{
		/// <remarks>
		/// DistanceToFollowStealthedCharacters: 'Float32' in DAI.<br/>
		/// Flags: Blittable | LayoutImmutable in DAI.<br/>
		/// Default: 0.0 in DAI.<br/>
		/// </remarks>
		float DistanceToFollowStealthedCharacters
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
