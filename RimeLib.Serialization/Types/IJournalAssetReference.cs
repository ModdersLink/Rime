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
	/// JournalAssetReference, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IJournalAssetReference
	{
		/// <remarks>
		/// PrimaryId: 'JournalCreationInfo' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// Default: { ContentType: null, ContentId: { Id: 0 } } in Morrison.<br/>
		/// </remarks>
		IJournalCreationInfo PrimaryId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OwnedReferences: 'JournalCreationInfo[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IJournalCreationInfo> OwnedReferences
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SharedReferences: 'JournalCreationInfo[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IJournalCreationInfo> SharedReferences
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
