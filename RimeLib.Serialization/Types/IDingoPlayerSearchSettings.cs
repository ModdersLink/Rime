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
	/// DingoPlayerSearchSettings, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoPlayerSearchSettings :
		ISystemSettings
	{
		/// <remarks>
		/// AllowedNamespaces: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "cem_ea_id,ps3,xbox,steam" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string AllowedNamespaces
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// MaxResults: 'UInt32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 50 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint MaxResults
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
