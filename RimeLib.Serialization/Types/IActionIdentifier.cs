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
	/// ActionIdentifier, declared in Beyond, Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Beyond, Morrison.<br/>
	/// </remarks>
	public interface IActionIdentifier
	{
		/// <summary>
		/// The type of ActionIdentifier.Alias, which differs between games.
		/// </summary>
		/// <remarks>
		/// int: 'Int32' from Beyond.<br/>
		/// IChoreographerActionAlias: 'ChoreographerActionAlias' from Morrison.<br/>
		/// </remarks>
		public union AliasUnion(int, IChoreographerActionAlias);

		/// <remarks>
		/// Tags: 'ChoreographerActionTagList' in Beyond, Morrison.<br/>
		/// Flags: none in Beyond, Morrison.<br/>
		/// Default: { Tags: null } in Beyond, Morrison.<br/>
		/// </remarks>
		IChoreographerActionTagList Tags
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionBundleGuid: 'Guid' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: "00000000-0000-0000-0000-000000000000" in Beyond, Morrison.<br/>
		/// </remarks>
		Guid ActionBundleGuid
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ActionIndex: 'Int32' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: -1 in Beyond, Morrison.<br/>
		/// </remarks>
		int ActionIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Alias: 'Int32' in Beyond, 'ChoreographerActionAlias' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Blittable in Morrison.<br/>
		/// Default: -1 in Beyond, { Hash: 0 } in Morrison.<br/>
		/// </remarks>
		AliasUnion Alias
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreNoInputActions: 'Boolean' in Beyond, Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond, Morrison.<br/>
		/// Default: false in Beyond, Morrison.<br/>
		/// </remarks>
		bool IgnoreNoInputActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SourceEntity: 'UInt64' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: 0 in Morrison.<br/>
		/// </remarks>
		ulong SourceEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// IgnoreConcurrentActions: 'Boolean' in Morrison.<br/>
		/// Flags: Blittable | LayoutImmutable in Morrison.<br/>
		/// Default: false in Morrison.<br/>
		/// </remarks>
		bool IgnoreConcurrentActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
