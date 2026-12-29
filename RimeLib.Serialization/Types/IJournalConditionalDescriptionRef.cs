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
	/// JournalConditionalDescriptionRef, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IJournalConditionalDescriptionRef
	{
		/// <remarks>
		/// DescriptionCondition: 'ManagedPersistenceBoolProviderBase' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IManagedPersistenceBoolProviderBase? DescriptionCondition
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DescriptionReference: 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { StringId: 0 } in Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference DescriptionReference
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
