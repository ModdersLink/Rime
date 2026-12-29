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
	/// PilotSkillCategoryData, declared in Morrison.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Morrison.<br/>
	/// </remarks>
	public interface IPilotSkillCategoryData
	{
		/// <remarks>
		/// PilotSkillTiers: 'PilotSkillTierData[]' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		IList<IPilotSkillTierData> PilotSkillTiers
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Icon: 'TextureAsset' in Morrison.<br/>
		/// Flags: none in Morrison.<br/>
		/// </remarks>
		ITextureAsset? Icon
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DisplayName: 'BWLocalizedStringReference' in Morrison.<br/>
		/// Flags: Blittable in Morrison.<br/>
		/// Default: { StringId: 0 } in Morrison.<br/>
		/// </remarks>
		IBWLocalizedStringReference DisplayName
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
