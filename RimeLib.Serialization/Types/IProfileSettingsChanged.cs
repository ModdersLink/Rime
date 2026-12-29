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
	/// ProfileSettingsChanged, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IProfileSettingsChanged
	{
		/// <summary>
		/// The type of ProfileSettingsChanged.SettingsChanged, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x12f88aa1&gt;: '_type_0x12f88aa1[]' from Dingo.<br/>
		/// IList&lt;I_type_0x2a70478f&gt;: '_type_0x2a70478f[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union SettingsChangedUnion(IList<I_type_0x12f88aa1>, IList<I_type_0x2a70478f>);

		/// <remarks>
		/// SettingsChanged: '_type_0x12f88aa1[]' in Dingo, '_type_0x2a70478f[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		SettingsChangedUnion SettingsChanged
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
