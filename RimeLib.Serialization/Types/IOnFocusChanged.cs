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
	/// OnFocusChanged, declared in FC25, FC26.
	/// </summary>
	/// <remarks>
	/// Flags: Blittable | ValueType in FC25, FC26.<br/>
	/// </remarks>
	public interface IOnFocusChanged
	{
		/// <remarks>
		/// FocusedEntity: 'EcsEntityHandle' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { State: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IEcsEntityHandle FocusedEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnfocusedEntity: 'EcsEntityHandle' in FC25, FC26.<br/>
		/// Flags: Blittable in FC25, FC26.<br/>
		/// Default: { State: 0 } in FC25, FC26.<br/>
		/// </remarks>
		IEcsEntityHandle UnfocusedEntity
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UnfocusedIndex: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int UnfocusedIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FocusedIndex: 'Int32' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		int FocusedIndex
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PlayerId: 'LocalPlayerId' in FC25, FC26.<br/>
		/// Flags: Blittable | LayoutImmutable in FC25, Blittable in FC26.<br/>
		/// Default: 0 in FC25, FC26.<br/>
		/// </remarks>
		LocalPlayerId PlayerId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
