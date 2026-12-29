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
	/// InputActionComboFilter, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IInputActionComboFilter
	{
		/// <summary>
		/// The type of InputActionComboFilter.Action1, which differs between games.
		/// </summary>
		/// <remarks>
		/// IInputConceptToEntryInputActionMapping?: 'InputConceptToEntryInputActionMapping' from Incom, Walrus.<br/>
		/// IEntryInputActionMappingData?: 'EntryInputActionMappingData' from Whiteshark.<br/>
		/// </remarks>
		public union Action1Union(IInputConceptToEntryInputActionMapping?, IEntryInputActionMappingData?);

		/// <summary>
		/// The type of InputActionComboFilter.Action2, which differs between games.
		/// </summary>
		/// <remarks>
		/// IInputConceptToEntryInputActionMapping?: 'InputConceptToEntryInputActionMapping' from Incom, Walrus.<br/>
		/// IEntryInputActionMappingData?: 'EntryInputActionMappingData' from Whiteshark.<br/>
		/// </remarks>
		public union Action2Union(IInputConceptToEntryInputActionMapping?, IEntryInputActionMappingData?);

		/// <remarks>
		/// Action1: 'InputConceptToEntryInputActionMapping' in Incom, Walrus, 'EntryInputActionMappingData' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		Action1Union Action1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Action2: 'InputConceptToEntryInputActionMapping' in Incom, Walrus, 'EntryInputActionMappingData' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		Action2Union Action2
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// TimeLimit: 'Float32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 0.1 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		float TimeLimit
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ComboAction: 'Int32' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: 899534898 in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		int ComboAction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
