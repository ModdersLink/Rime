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
	/// InputActionComboEntityData, declared in Incom, Walrus, Whiteshark.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Incom, Walrus, Whiteshark.<br/>
	/// </remarks>
	public interface IInputActionComboEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of InputActionComboEntityData.Button1, which differs between games.
		/// </summary>
		/// <remarks>
		/// IInputConceptToEntryInputActionMapping?: 'InputConceptToEntryInputActionMapping' from Incom, Walrus.<br/>
		/// IEntryInputActionMappingData?: 'EntryInputActionMappingData' from Whiteshark.<br/>
		/// </remarks>
		public union Button1Union(IInputConceptToEntryInputActionMapping?, IEntryInputActionMappingData?);

		/// <summary>
		/// The type of InputActionComboEntityData.Button2, which differs between games.
		/// </summary>
		/// <remarks>
		/// IInputConceptToEntryInputActionMapping?: 'InputConceptToEntryInputActionMapping' from Incom, Walrus.<br/>
		/// IEntryInputActionMappingData?: 'EntryInputActionMappingData' from Whiteshark.<br/>
		/// </remarks>
		public union Button2Union(IInputConceptToEntryInputActionMapping?, IEntryInputActionMappingData?);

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
		/// Button1: 'InputConceptToEntryInputActionMapping' in Incom, Walrus, 'EntryInputActionMappingData' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		Button1Union Button1
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Button2: 'InputConceptToEntryInputActionMapping' in Incom, Walrus, 'EntryInputActionMappingData' in Whiteshark.<br/>
		/// Flags: none in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		Button2Union Button2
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

		/// <remarks>
		/// Enabled: 'Boolean' in Incom, Walrus, Whiteshark.<br/>
		/// Flags: Blittable | LayoutImmutable in Incom, Walrus, Whiteshark.<br/>
		/// Default: true in Incom, Walrus, Whiteshark.<br/>
		/// </remarks>
		bool Enabled
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
