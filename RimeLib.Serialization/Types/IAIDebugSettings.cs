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
	/// AIDebugSettings, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// </remarks>
	public interface IAIDebugSettings :
		IAsset
	{
		/// <remarks>
		/// Entries: 'AIDebugSettingsEntry' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Categories: null, Headers: null } in Glacier.<br/>
		/// </remarks>
		IAIDebugSettingsEntry Entries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ClientEntries: 'AIDebugSettingsEntry' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// Default: { Categories: null, Headers: null } in Glacier.<br/>
		/// </remarks>
		IAIDebugSettingsEntry ClientEntries
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Actions: 'AIDebugActionEntry[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAIDebugActionEntry> Actions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// _field_0x7ad77b90: 'Boolean' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: true in Glacier.<br/>
		/// </remarks>
		bool _field_0x7ad77b90
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
