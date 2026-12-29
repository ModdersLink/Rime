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
	/// DingoSeasonData, declared in Dingo, Dingo_1.0.32.5.
	/// </summary>
	/// <remarks>
	/// Flags: ValueType in Dingo, Dingo_1.0.32.5.<br/>
	/// </remarks>
	public interface IDingoSeasonData
	{
		/// <summary>
		/// The type of DingoSeasonData.Presentation, which differs between games.
		/// </summary>
		/// <remarks>
		/// I_type_0x86ba06c0: '_type_0x86ba06c0' from Dingo.<br/>
		/// I_type_0x5bfb1777: '_type_0x5bfb1777' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union PresentationUnion(I_type_0x86ba06c0, I_type_0x5bfb1777);

		/// <summary>
		/// The type of DingoSeasonData.AssetOverrides, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0x933d6a41&gt;: '_type_0x933d6a41[]' from Dingo.<br/>
		/// IList&lt;I_type_0x23c5bad6&gt;: '_type_0x23c5bad6[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union AssetOverridesUnion(IList<I_type_0x933d6a41>, IList<I_type_0x23c5bad6>);

		/// <summary>
		/// The type of DingoSeasonData.UIAssets, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;I_type_0xa7e76fd8&gt;: '_type_0xa7e76fd8[]' from Dingo.<br/>
		/// IList&lt;I_type_0x64d355d8&gt;: '_type_0x64d355d8[]' from Dingo_1.0.32.5.<br/>
		/// </remarks>
		public union UIAssetsUnion(IList<I_type_0xa7e76fd8>, IList<I_type_0x64d355d8>);

		/// <remarks>
		/// Presentation: '_type_0x86ba06c0' in Dingo, '_type_0x5bfb1777' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: { Title: "", _field_0x4e58f89e: false } in Dingo, { Title: "", _field_0x4d60368b: false } in Dingo_1.0.32.5.<br/>
		/// </remarks>
		PresentationUnion Presentation
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// AssetOverrides: '_type_0x933d6a41[]' in Dingo, '_type_0x23c5bad6[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		AssetOverridesUnion AssetOverrides
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// EndTimeMS: 'Int64' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		long EndTimeMS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// StartTimeMS: 'Int64' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		long StartTimeMS
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SeasonId: 'CString' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: "" in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		string SeasonId
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// UIAssets: '_type_0xa7e76fd8[]' in Dingo, '_type_0x64d355d8[]' in Dingo_1.0.32.5.<br/>
		/// Flags: none in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		UIAssetsUnion UIAssets
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// FrostbiteSeason: 'FrostbiteSeason' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: 0 in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		FrostbiteSeason FrostbiteSeason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// SubSeason: 'Boolean' in Dingo, Dingo_1.0.32.5.<br/>
		/// Flags: Blittable in Dingo, Dingo_1.0.32.5.<br/>
		/// Default: false in Dingo, Dingo_1.0.32.5.<br/>
		/// </remarks>
		bool SubSeason
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
