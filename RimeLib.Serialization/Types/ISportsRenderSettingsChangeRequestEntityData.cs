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
	/// SportsRenderSettingsChangeRequestEntityData, declared in FC25, Madden25.
	/// </summary>
	/// <remarks>
	/// Flags: Class in FC25, Madden25.<br/>
	/// </remarks>
	public interface ISportsRenderSettingsChangeRequestEntityData :
		IEntityData
	{
		/// <remarks>
		/// AvailableSettings: 'SportsRenderSettingsAsset[]' in FC25, Madden25.<br/>
		/// Flags: none in FC25, Madden25.<br/>
		/// </remarks>
		IList<ISportsRenderSettingsAsset?> AvailableSettings
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SettingsIndex: 'Int32' in FC25, Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Madden25.<br/>
		/// Default: 0 in FC25, Madden25.<br/>
		/// </remarks>
		int SettingsIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ForceTransparentDecalsOn: 'Boolean' in Madden25.<br/>
		/// Flags: Blittable | LayoutImmutable in Madden25.<br/>
		/// Default: false in Madden25.<br/>
		/// </remarks>
		bool ForceTransparentDecalsOn
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
