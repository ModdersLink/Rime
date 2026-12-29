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
	/// CinematicFidelitySetting, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface ICinematicFidelitySetting
	{
		/// <remarks>
		/// PlatformSpecificSettings: 'CinematicFidelityPlatformSetting[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<ICinematicFidelityPlatformSetting> PlatformSpecificSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// CinematicFidelityTag: 'PackedEnumerationInt' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Item: null } in Glacier.<br/>
		/// </remarks>
		IPackedEnumerationInt CinematicFidelityTag
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DefaultPlatformSettings: 'CinematicFidelityPlatformSetting' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: { Platform: 11, FramerateCap: 0, PlatformMode: 0, _field_0x3b33fbde: false, _field_0x7fe5caa9: false } in Glacier.<br/>
		/// </remarks>
		ICinematicFidelityPlatformSetting DefaultPlatformSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FidelityType: 'CinematicFidelity' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 1 in Glacier.<br/>
		/// </remarks>
		CinematicFidelity FidelityType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
