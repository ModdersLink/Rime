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
	/// ScalableFloatAttribute, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IScalableFloatAttribute :
		ITypeInfoAttribute
	{
		/// <remarks>
		/// ScalableData: 'ScalableFloatData' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { LevelOverrides: null, CreatureDifficultyType: 0, LevelGap: 1, ScalingType: 1, LinearModifier: 0.0, ScalingSource: 0 } in Beyond, { LevelOverrides: null, LevelGap: 1, CreatureDifficultyType: 0, LinearModifier: 0.0, ScalingSource: 0, ScalingType: 1 } in Morrison.<br/>
		/// </remarks>
		IScalableFloatData ScalableData
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
