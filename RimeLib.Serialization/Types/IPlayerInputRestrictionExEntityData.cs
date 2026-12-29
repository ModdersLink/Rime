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
	/// PlayerInputRestrictionExEntityData, declared in Beyond, Incom.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Beyond, Incom.<br/>
	/// </remarks>
	public interface IPlayerInputRestrictionExEntityData :
		IEntityData
	{
		/// <remarks>
		/// ExclusionInputs: 'InputRestrictionEntryInputActions' in Beyond, Incom.<br/>
		/// Flags: none in Beyond, Incom.<br/>
		/// </remarks>
		IInputRestrictionEntryInputActions? ExclusionInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RestrictedInputs: 'InputRestrictionEntryInputActions' in Beyond, Incom.<br/>
		/// Flags: none in Beyond, Incom.<br/>
		/// </remarks>
		IInputRestrictionEntryInputActions? RestrictedInputs
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// PreviousRestrictionsPersist: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: true in Beyond.<br/>
		/// </remarks>
		bool PreviousRestrictionsPersist
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OverridePreviousInputRestriction: 'Boolean' in Beyond.<br/>
		/// Flags: Blittable | LayoutImmutable in Beyond.<br/>
		/// Default: false in Beyond.<br/>
		/// </remarks>
		bool OverridePreviousInputRestriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
