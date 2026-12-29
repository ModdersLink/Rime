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
	/// MultiplierSet, declared in Casablanca, Glacier, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IMultiplierSet :
		IDataContainer
	{
		/// <summary>
		/// The type of MultiplierSet.GameMode, which differs between games.
		/// </summary>
		/// <remarks>
		/// IStatCategoryData?: 'StatCategoryData' from Casablanca, Glacier, Kingston.<br/>
		/// IStatsCategoryBaseData?: 'StatsCategoryBaseData' from Tunguska.<br/>
		/// </remarks>
		public union GameModeUnion(IStatCategoryData?, IStatsCategoryBaseData?);

		/// <remarks>
		/// GameMode: 'StatCategoryData' in Casablanca, Glacier, Kingston, 'StatsCategoryBaseData' in Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		GameModeUnion GameMode
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Multipliers: 'MultiplierElement[]' in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Glacier, Kingston, Tunguska.<br/>
		/// </remarks>
		IList<IMultiplierElement?> Multipliers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
