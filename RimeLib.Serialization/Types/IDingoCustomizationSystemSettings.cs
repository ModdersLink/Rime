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
	/// DingoCustomizationSystemSettings, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoCustomizationSystemSettings :
		ISystemSettings
	{
		/// <summary>
		/// The type of DingoCustomizationSystemSettings.RandomRecipeLists, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0xaa12a4e3?&gt;: '_type_0xaa12a4e3[]' from Dingo.<br/>
		/// IList&lt;I_type_0x0f87e49c?&gt;: '_type_0x0f87e49c[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union RandomRecipeListsUnion(IList<I_type_0xaa12a4e3?>, IList<I_type_0x0f87e49c?>);

		/// <remarks>
		/// NamedRecipeGroups: 'DingoNamedCharacterRecipeGroupAsset[]' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		IList<IDingoNamedCharacterRecipeGroupAsset?> NamedRecipeGroups
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// RandomRecipeLists: '_type_0xaa12a4e3[]' in Dingo, '_type_0x0f87e49c[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		RandomRecipeListsUnion RandomRecipeLists
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// OfflineLoadoutVersion: 'UInt32' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 1 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		uint OfflineLoadoutVersion
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// DormantInReplay: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool DormantInReplay
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SecsRecipeCooldown: 'Float32' in Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo_1.0.32.5.<br/>
		/// Default: -1.0 in Dingo_1.0.32.5.<br/>
		/// </remarks>
		float SecsRecipeCooldown
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
