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
	/// DifficultySettings, declared in DAI, Excalibur.
	/// </summary>
	/// <remarks>
	/// Flags: Class in DAI, Blittable | ValueType in Excalibur.<br/>
	/// </remarks>
	public interface IDifficultySettings :
		IBWGameplaySettings
	{
		/// <remarks>
		/// Modes: 'DifficultyMode[]' in DAI.<br/>
		/// Flags: none in DAI.<br/>
		/// </remarks>
		IList<IDifficultyMode?> Modes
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

		/// <remarks>
		/// RetryLimitPerSession: 'Int32' in Excalibur.<br/>
		/// Flags: Blittable | LayoutImmutable in Excalibur.<br/>
		/// Default: 0 in Excalibur.<br/>
		/// </remarks>
		int RetryLimitPerSession
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
