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
	/// InputRestrictionAsset, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IInputRestrictionAsset :
		IAsset
	{
		/// <remarks>
		/// RestrictedState: 'InputRestrictionState' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: { Name: "", ExcludedInputActions: null } in PVZGW1, PVZGW2, { ExcludedInputActions: null, Name: "" } in PVZGW3.<br/>
		/// </remarks>
		IInputRestrictionState RestrictedState
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
