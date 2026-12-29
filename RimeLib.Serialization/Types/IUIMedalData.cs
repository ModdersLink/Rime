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
	/// UIMedalData, declared in Casablanca, Kingston, Tunguska.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Kingston, Tunguska.<br/>
	/// </remarks>
	public interface IUIMedalData :
		IDataContainer
	{
		/// <remarks>
		/// MainMedals: 'UIMainMedalData[]' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		IList<IUIMainMedalData?> MainMedals
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeToReset: 'UIMedalTimeToReset' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: none in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		IUIMedalTimeToReset? TimeToReset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeLeftToReset: 'Boolean' in Casablanca, Kingston, Tunguska.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Kingston, Tunguska.<br/>
		/// Default: false in Casablanca, Kingston, Tunguska.<br/>
		/// </remarks>
		bool TimeLeftToReset
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
