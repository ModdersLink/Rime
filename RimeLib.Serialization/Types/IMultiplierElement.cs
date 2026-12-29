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
	/// MultiplierElement, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IMultiplierElement :
		IDataContainer
	{
		/// <summary>
		/// The type of MultiplierElement.Outcome, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStatCategoryData?: 'StatCategoryData' from Casablanca, Glacier, Kingston.<br/>
		/// IStatsCategoryBaseData?: 'StatsCategoryBaseData' from Tunguska.<br/>
		/// </remarks>
		public union OutcomeUnion(IStatCategoryData?, IStatsCategoryBaseData?);

		/// <remarks>
		/// Outcome: 'StatCategoryData' in Casablanca, Glacier, Kingston, 'StatsCategoryBaseData' in Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		OutcomeUnion Outcome
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Multiplier: 'Float32' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska, Blittable in Glacier.<br/>
		/// Default: 1.0 in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		float Multiplier
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
