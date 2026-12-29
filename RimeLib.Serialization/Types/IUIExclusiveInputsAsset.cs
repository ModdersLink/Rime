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
	/// UIExclusiveInputsAsset, declared in PVZGW1.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1.<br/>
	/// </remarks>
	public interface IUIExclusiveInputsAsset :
		IAsset
	{
		/// <remarks>
		/// ExclusiveInputConcepts: 'InputConceptIdentifiers[]' in PVZGW1.<br/>
		/// Flags: none in PVZGW1.<br/>
		/// </remarks>
		IList<InputConceptIdentifiers> ExclusiveInputConcepts
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
