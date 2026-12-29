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
	/// CreditsRollEntry, declared in Contact, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Contact, Morrison.<br/>
	/// </remarks>
	public interface ICreditsRollEntry
	{
		/// <summary>
		/// The type of CreditsRollEntry.Title, which differs between games.
		/// </summary>
		/// <remarks>
		/// ILocalizedStringReference: 'LocalizedStringReference' from Contact.<br/>
		/// IBWLocalizedStringReference: 'BWLocalizedStringReference' from Morrison.<br/>
		/// </remarks>
		public union TitleUnion(ILocalizedStringReference, IBWLocalizedStringReference);

		/// <remarks>
		/// Title: 'LocalizedStringReference' in Contact, 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Contact, Morrison.<br/>
		/// Default: { StringId: 0 } in Contact, Morrison.<br/>
		/// </remarks>
		TitleUnion Title
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// HeaderStyle: 'Int32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 2 in Contact, Morrison.<br/>
		/// </remarks>
		int HeaderStyle
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ColumnCount: 'Int32' in Contact, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Contact, Morrison.<br/>
		/// Default: 1 in Contact, Morrison.<br/>
		/// </remarks>
		int ColumnCount
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Items: 'CreditsRollItem[]' in Contact, Morrison.<br/>
		/// Flags: none in Contact, Morrison.<br/>
		/// </remarks>
		IList<ICreditsRollItem> Items
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ReferenceName: 'CString' in Morrison.<br/>
		/// Flags: LayoutImmutable in Morrison.<br/>
		/// Default: "" in Morrison.<br/>
		/// </remarks>
		string ReferenceName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
