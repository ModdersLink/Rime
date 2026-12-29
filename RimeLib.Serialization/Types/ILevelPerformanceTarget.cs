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
	/// LevelPerformanceTarget, declared in Contact.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Contact.<br/>
	/// Default of SystemSettings.Name: "LevelPerformanceTarget" in Contact.<br/>
	/// </remarks>
	public interface ILevelPerformanceTarget :
		ISystemSettings
	{
		/// <remarks>
		/// PerformanceTargets: 'LevelPerformanceTargetInfo[]' in Contact.<br/>
		/// Flags: none in Contact.<br/>
		/// </remarks>
		IList<ILevelPerformanceTargetInfo> PerformanceTargets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
