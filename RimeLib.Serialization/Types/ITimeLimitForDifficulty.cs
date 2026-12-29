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
	/// TimeLimitForDifficulty, declared in Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Excalibur.<br/>
	/// </remarks>
	public interface ITimeLimitForDifficulty
	{
		/// <remarks>
		/// TimeLimits: 'Float32[]' in Excalibur.<br/>
		/// Flags: none in Excalibur.<br/>
		/// </remarks>
		IList<float> TimeLimits
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Difficulty: 'DifficultyLevel' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		DifficultyLevel Difficulty
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
