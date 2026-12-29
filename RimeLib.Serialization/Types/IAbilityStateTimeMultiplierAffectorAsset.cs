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
	/// AbilityStateTimeMultiplierAffectorAsset, declared in Glacier.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier.<br/>
	/// Default of VariableAffectorAsset.Variable: 2 in Glacier.<br/>
	/// Default of AffectorAsset.NetworkingMode: 1 in Glacier.<br/>
	/// </remarks>
	public interface IAbilityStateTimeMultiplierAffectorAsset :
		IVariableAffectorAsset
	{
		/// <remarks>
		/// EntryTagIds: 'UInt32[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<uint> EntryTagIds
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
