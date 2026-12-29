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
	/// AIBuffRestrictorData, declared in PVZGW1, PVZGW2, PVZGW3.
	/// </summary>
	/// <remarks>
	/// Flags: Class in PVZGW1, PVZGW2, PVZGW3.<br/>
	/// </remarks>
	public interface IAIBuffRestrictorData :
		IBuffRestrictorData
	{
		/// <summary>
		/// The type of AIBuffRestrictorData.ExcludedAI, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ICustomizeCharacterData?&gt;: 'CustomizeCharacterData[]' from PVZGW1, PVZGW2.<br/>
		/// IList&lt;ICustomizePVZCharacterData?&gt;: 'CustomizePVZCharacterData[]' from PVZGW3.<br/>
		/// </remarks>
		public union ExcludedAIUnion(IList<ICustomizeCharacterData?>, IList<ICustomizePVZCharacterData?>);

		/// <remarks>
		/// Restriction: 'StateRestriction' in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Flags: Blittable | LayoutImmutable in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// Default: 0 in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		StateRestriction Restriction
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// ExcludedAI: 'CustomizeCharacterData[]' in PVZGW1, PVZGW2, 'CustomizePVZCharacterData[]' in PVZGW3.<br/>
		/// Flags: none in PVZGW1, PVZGW2, PVZGW3.<br/>
		/// </remarks>
		ExcludedAIUnion ExcludedAI
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
