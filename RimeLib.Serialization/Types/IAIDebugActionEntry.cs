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
	/// AIDebugActionEntry, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Glacier.<br/>
	/// </remarks>
	public interface IAIDebugActionEntry
	{
		/// <remarks>
		/// ComboKeys: 'AIDebugActionComboEntry[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAIDebugActionComboEntry> ComboKeys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Keys: 'AIDebugActionKey[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IAIDebugActionKey> Keys
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionType: 'AIDebugActionEntryType' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: 0 in Glacier.<br/>
		/// </remarks>
		AIDebugActionEntryType ActionType
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action: 'AIDebugAction' in Glacier.<br/>
		/// Flags: Blittable in Glacier.<br/>
		/// Default: -1 in Glacier.<br/>
		/// </remarks>
		AIDebugAction Action
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
