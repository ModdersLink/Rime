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
	/// SoundProviderEntityData, declared in Casablanca, Glacier, Incom, Kingston, Walrus.
	/// </summary>
	/// <remarks>
	/// Flags: Class in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
	/// </remarks>
	public interface ISoundProviderEntityData :
		IEntityData
	{
		/// <summary>
		/// The type of SoundProviderEntityData.SoundBank, which differs between games.
		/// </summary>
		/// <remarks>
		/// IList&lt;ISoundAsset?&gt;: 'SoundAsset[]' from Casablanca, Incom, Walrus.<br/>
		/// IList&lt;ILegacyBaseSoundAsset?&gt;: 'LegacyBaseSoundAsset[]' from Glacier, Kingston.<br/>
		/// </remarks>
		public union SoundBankUnion(IList<ISoundAsset?>, IList<ILegacyBaseSoundAsset?>);

		/// <remarks>
		/// SoundBank: 'SoundAsset[]' in Casablanca, Incom, Walrus, 'LegacyBaseSoundAsset[]' in Glacier, Kingston.<br/>
		/// Flags: none in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		SoundBankUnion SoundBank
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}

		/// <remarks>
		/// Index: 'Int32' in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// Flags: Blittable | LayoutImmutable in Casablanca, Incom, Kingston, Walrus, Blittable in Glacier.<br/>
		/// Default: 0 in Casablanca, Glacier, Incom, Kingston, Walrus.<br/>
		/// </remarks>
		int Index
		{
			get => throw new NotImplementedException();
			set => throw new NotImplementedException();
		}
	}
}
