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
	/// ProfileSettingsLoaded, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IProfileSettingsLoaded
	{
		/// <summary>
		/// The type of ProfileSettingsLoaded.EventInfo, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x08723bf9: '_type_0x08723bf9' from Dingo.<br/>
		/// I_type_0x9cd1d82c: '_type_0x9cd1d82c' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union EventInfoUnion(I_type_0x08723bf9, I_type_0x9cd1d82c);

		/// <remarks>
		/// EventInfo: '_type_0x08723bf9' in Dingo, '_type_0x9cd1d82c' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Error: 0, _field_0x2f4b5254: 0 } in Dingo, { Error: 0, _field_0xd58927b5: 0 } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		EventInfoUnion EventInfo
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
