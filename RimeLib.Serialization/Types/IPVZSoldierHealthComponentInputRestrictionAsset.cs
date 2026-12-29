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
	/// PVZSoldierHealthComponentInputRestrictionAsset, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IPVZSoldierHealthComponentInputRestrictionAsset :
		IAsset
	{
		/// <remarks>
		/// ExcludedInputActions: 'Int32[]' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IList<int> ExcludedInputActions
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
