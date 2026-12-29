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
	/// DiceGameplayFeatureList, declared in Casablanca.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca.<br/>
	/// </remarks>
	public interface IDiceGameplayFeatureList :
		IAsset
	{
		/// <remarks>
		/// ScheduleExpression: 'DiceExpression' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IDiceExpression? ScheduleExpression
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Features: 'DiceGameplayFeature[]' in Casablanca.<br/>
		/// Flags: none in Casablanca.<br/>
		/// </remarks>
		IList<IDiceGameplayFeature> Features
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
