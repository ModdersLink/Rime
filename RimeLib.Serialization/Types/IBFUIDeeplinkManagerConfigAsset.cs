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
	/// BFUIDeeplinkManagerConfigAsset, declared in Glacier, Kingston.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Glacier, Kingston.<br/>
	/// </remarks>
	public interface IBFUIDeeplinkManagerConfigAsset :
		IDataContainerPolicyAsset
	{
		/// <remarks>
		/// DeeplinkDataBinding: 'DiceDataBindingDefinitionReference' in Glacier, Kingston.<br/>
		/// Flags: none in Glacier, Kingston.<br/>
		/// Default: { TypeRef: { TypeInfo: null, Asset: null }, Asset: null } in Glacier, { Asset: null } in Kingston.<br/>
		/// </remarks>
		IDiceDataBindingDefinitionReference DeeplinkDataBinding
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DeeplinkTargets: 'BFUIDeeplinkTarget[]' in Glacier.<br/>
		/// Flags: none in Glacier.<br/>
		/// </remarks>
		IList<IBFUIDeeplinkTarget> DeeplinkTargets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
