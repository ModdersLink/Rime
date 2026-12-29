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
	/// IFilterSettingDataEnum, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IIFilterSettingDataEnum :
		IDataContainer
	{
		/// <remarks>
		/// DisallowedPlatforms: 'GamePlatform[]' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// </remarks>
		IList<GamePlatform> DisallowedPlatforms
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayName: 'CString' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, LayoutImmutable in Kingston.<br/>
		/// </remarks>
		string DisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
